using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Auth;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.IntegrationTests.Database;

/// <summary>Creates a fresh user per test (random mobile), so tests never affect each other.</summary>
public static class TestUsers
{
    public const string Password = "Test-Password-1!";

    /// <param name="villageIds">Villages the user works in; Shivapur when none are given.</param>
    public static async Task<User> CreateAsync(DatabaseFixture fixture, int roleId, params int[] villageIds)
    {
        await using var db = fixture.CreateContext();
        var user = new User { FullName = $"Test user (role {roleId})", Mobile = NewMobile() };
        user.PasswordHash = new PasswordHashService().Hash(user, Password);
        user.UserRoles.Add(new UserRole { RoleId = roleId });
        foreach (var villageId in villageIds.Length > 0 ? villageIds : [LocationSeed.ShivapurId])
        {
            user.UserVillages.Add(new UserVillage { VillageId = villageId });
        }

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public static string NewMobile() => "7" + Random.Shared.NextInt64(100_000_000, 999_999_999);
}
