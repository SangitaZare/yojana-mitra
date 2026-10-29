using Microsoft.EntityFrameworkCore;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;
using YojanaMitra.Infrastructure.Persistence;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.IntegrationTests.Database;

[Collection(DatabaseCollection.Name)]
public class DatabaseSchemaTests(DatabaseFixture fixture)
{
    [Fact]
    public void Model_HasNoChangesMissingFromMigrations()
    {
        using var db = fixture.CreateContext();

        // Fails if someone changes an entity or configuration but forgets "dotnet ef migrations add".
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Seed_OnlyPmKisanIsActiveAndVerified()
    {
        await using var db = fixture.CreateContext();

        var active = await db.Schemes.Where(s => s.IsActive).ToListAsync();

        var pmKisan = Assert.Single(active);
        Assert.Equal("PM_KISAN", pmKisan.Code);
        Assert.False(pmKisan.NeedsVerification);
        Assert.NotNull(pmKisan.LastVerifiedOn);
        Assert.NotNull(pmKisan.SourceUrl);
    }

    [Fact]
    public async Task Seed_PmKisanHasTwoIncludeAndSixExcludeRules_OtherSchemesHaveNone()
    {
        await using var db = fixture.CreateContext();

        var rules = await db.EligibilityRules.ToListAsync();

        Assert.All(rules, r => Assert.Equal(SchemeSeed.PmKisanId, r.SchemeId));
        Assert.Equal(2, rules.Count(r => r.RuleType == RuleType.Include));
        Assert.Equal(6, rules.Count(r => r.RuleType == RuleType.Exclude));
    }

    [Fact]
    public async Task Seed_SahayakCannotDeleteVillagersOrManageSchemes()
    {
        await using var db = fixture.CreateContext();

        var sahayakCodes = await db.RolePermissions
            .Where(rp => rp.RoleId == IdentitySeed.SahayakRoleId)
            .Select(rp => rp.Permission.Code)
            .ToListAsync();

        Assert.Equal(8, sahayakCodes.Count);
        Assert.DoesNotContain("Villagers.Delete", sahayakCodes);
        Assert.DoesNotContain("Schemes.Manage", sahayakCodes);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("12ab")]
    [InlineData("123456789012")]
    public async Task AadhaarLast4_DatabaseRejectsAnythingButFourDigits(string aadhaar)
    {
        await using var db = fixture.CreateContext();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var household = await AddHouseholdWithHeadAsync(db, aadhaar: "4821");

        household.Members.Add(NewPerson(isHead: false, aadhaar));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Household_AllowsOnlyOneHead()
    {
        await using var db = fixture.CreateContext();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var household = await AddHouseholdWithHeadAsync(db, aadhaar: null);

        household.Members.Add(NewPerson(isHead: true, aadhaar: null));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Household_DeleteIsSoft_RowKeptButHidden()
    {
        await using var db = fixture.CreateContext();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var household = await AddHouseholdWithHeadAsync(db, aadhaar: null);

        db.Households.Remove(household);
        await db.SaveChangesAsync();

        db.ChangeTracker.Clear();
        Assert.False(await db.Households.AnyAsync(h => h.Id == household.Id));
        Assert.False(await db.People.AnyAsync(p => p.HouseholdId == household.Id));
        var row = await db.Households.IgnoreQueryFilters().SingleAsync(h => h.Id == household.Id);
        Assert.True(row.IsDeleted);
        Assert.NotNull(row.DeletedAtUtc);
    }

    private static async Task<Household> AddHouseholdWithHeadAsync(YojanaMitraDbContext db, string? aadhaar)
    {
        var suffix = Random.Shared.Next(10000, 99999).ToString();
        var user = new User { FullName = "Test Sahayak", Mobile = "80000" + suffix, PasswordHash = "x" };
        var household = new Household
        {
            VillageId = LocationSeed.ShivapurId,
            YojanaPatraNo = "YM-TEST-" + suffix,
            CreatedByUser = user,
            Members = { NewPerson(isHead: true, aadhaar) },
        };
        db.Households.Add(household);
        await db.SaveChangesAsync();
        return household;
    }

    private static Person NewPerson(bool isHead, string? aadhaar) => new()
    {
        IsHead = isHead,
        FullNameEn = "Test Person",
        Gender = Gender.Female,
        DateOfBirth = new DateOnly(1980, 1, 1),
        RelationToHead = isHead ? RelationToHead.Self : RelationToHead.Daughter,
        MaritalStatus = MaritalStatus.Married,
        AadhaarLast4 = aadhaar,
    };
}
