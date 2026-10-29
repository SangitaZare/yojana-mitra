using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;
using static YojanaMitra.Infrastructure.Persistence.Seed.FactDefinitionSeed;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>
/// Development-only data: 4 staff users and fictional families (PROJECT_BRIEF.md section 9).
/// Runs at API startup in Development. Does nothing if users already exist.
/// The shared dev password comes from user-secrets ("DevSeed:Password"), never from code.
/// </summary>
public class DevDataSeeder(YojanaMitraDbContext db, IConfiguration configuration, ILogger<DevDataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if ((await db.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
        {
            logger.LogWarning("Database has pending migrations; skipping dev seed. Run 'dotnet ef database update' first");
            return;
        }

        if (await db.Users.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Dev seed skipped: users already exist");
            return;
        }

        var password = configuration["DevSeed:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Dev seed skipped: set DevSeed:Password with 'dotnet user-secrets set'");
            return;
        }

        var users = CreateUsers(password);
        db.Users.AddRange(users.All);
        await db.SaveChangesAsync(cancellationToken);

        db.Households.AddRange(CreateFamilies(users.Sunita.Id));
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Dev seed added {UserCount} users and {HouseholdCount} households",
            users.All.Length, await db.Households.CountAsync(cancellationToken));
    }

    private sealed record SeedUsers(User Kavita, User Anil, User Sunita, User Rahul)
    {
        public User[] All => [Kavita, Anil, Sunita, Rahul];
    }

    private static SeedUsers CreateUsers(string password)
    {
        var hasher = new PasswordHasher<User>();
        int[] allVillages = [LocationSeed.ShivapurId, LocationSeed.PimpalgaonId, LocationSeed.SonwadiId, LocationSeed.WadgaonId, LocationSeed.RajurId];

        User NewUser(string name, string mobile, AppLanguage language, int roleId, params int[] villageIds)
        {
            var user = new User { FullName = name, Mobile = mobile, PreferredLanguage = language };
            user.PasswordHash = hasher.HashPassword(user, password);
            user.UserRoles.Add(new UserRole { RoleId = roleId });
            foreach (var villageId in villageIds)
            {
                user.UserVillages.Add(new UserVillage { VillageId = villageId });
            }
            return user;
        }

        return new SeedUsers(
            Kavita: NewUser("Kavita Joshi", "9000000001", AppLanguage.En, IdentitySeed.AdminRoleId, allVillages),
            Anil: NewUser("Anil Deshmukh", "9000000002", AppLanguage.Mr, IdentitySeed.SupervisorRoleId, allVillages),
            Sunita: NewUser("Sunita Pawar", "9000000003", AppLanguage.Mr, IdentitySeed.SahayakRoleId, LocationSeed.ShivapurId),
            Rahul: NewUser("Rahul Gaikwad", "9000000004", AppLanguage.Mr, IdentitySeed.SahayakRoleId, LocationSeed.PimpalgaonId));
    }

    /// <summary>Fictional families. Laxmibai Shinde matches the journey in PROJECT_BRIEF.md section 3.</summary>
    private static List<Household> CreateFamilies(int sahayakId)
    {
        var consentAt = new DateTime(2026, 10, 12, 5, 30, 0, DateTimeKind.Utc); // 11:00 IST

        Person Member(string nameEn, string nameMr, Gender gender, DateOnly dob, RelationToHead relation,
            MaritalStatus marital, string? occupation, string? aadhaarLast4 = null, string? mobile = null, bool isStudent = false)
        {
            var person = new Person
            {
                IsHead = relation == RelationToHead.Self,
                FullNameEn = nameEn, FullNameMr = nameMr, Gender = gender, DateOfBirth = dob,
                RelationToHead = relation, MaritalStatus = marital, Occupation = occupation,
                AadhaarLast4 = aadhaarLast4, Mobile = mobile, IsStudent = isStudent,
            };
            // Consent is recorded together with the details, never after.
            person.Consents.Add(new ConsentRecord { GivenAtUtc = consentAt, CollectedByUserId = sahayakId, Method = ConsentMethod.Verbal });
            return person;
        }

        // 1. Laxmibai Shinde: 62, widow, farm labourer, 1.5 acres in her own name, no LPG.
        var laxmibai = Member("Laxmibai Shinde", "लक्ष्मीबाई शिंदे", Gender.Female, new DateOnly(1964, 3, 15),
            RelationToHead.Self, MaritalStatus.Widowed, "Farm labourer", aadhaarLast4: "4821", mobile: "9000003410");
        laxmibai.Facts.Add(new PersonFact { FactKey = OwnsLandInOwnName, Value = "true", UpdatedAtUtc = consentAt });
        laxmibai.Facts.Add(new PersonFact { FactKey = LandAcres, Value = "1.5", UpdatedAtUtc = consentAt });
        laxmibai.Facts.Add(new PersonFact { FactKey = InstitutionalLandholder, Value = "false", UpdatedAtUtc = consentAt });

        var shinde = new Household
        {
            VillageId = LocationSeed.ShivapurId, YojanaPatraNo = "YM-26-00418", CreatedByUserId = sahayakId,
            RationCardType = RationCardType.Yellow, HouseType = HouseType.Pucca,
            CookingFuel = CookingFuel.Firewood, HasLpgConnection = false,
            Members =
            {
                laxmibai,
                Member("Ganesh Shinde", "गणेश शिंदे", Gender.Male, new DateOnly(1992, 6, 10), RelationToHead.Son, MaritalStatus.Married, "Farmer"),
                Member("Savita Shinde", "सविता शिंदे", Gender.Female, new DateOnly(1996, 1, 20), RelationToHead.DaughterInLaw, MaritalStatus.Married, "Homemaker"),
                Member("Om Shinde", "ओम शिंदे", Gender.Male, new DateOnly(2018, 2, 5), RelationToHead.Grandson, MaritalStatus.Unmarried, "Student", isStudent: true),
            },
            Facts =
            {
                new HouseholdFact { FactKey = FamilyPaidIncomeTax, Value = "false", UpdatedAtUtc = consentAt },
                new HouseholdFact { FactKey = GovtEmployeeInFamilyNonGroupD, Value = "false", UpdatedAtUtc = consentAt },
                new HouseholdFact { FactKey = MonthlyPensionNonGroupD, Value = "0", UpdatedAtUtc = consentAt },
                new HouseholdFact { FactKey = PractisingProfessionalInFamily, Value = "false", UpdatedAtUtc = consentAt },
                new HouseholdFact { FactKey = ConstitutionalPostHolderInFamily, Value = "false", UpdatedAtUtc = consentAt },
            },
        };

        // 2. Gopal Jadhav: new family, eligibility not checked yet (no facts).
        var jadhav = new Household
        {
            VillageId = LocationSeed.ShivapurId, YojanaPatraNo = "YM-26-00419", CreatedByUserId = sahayakId,
            RationCardType = RationCardType.Orange, HouseType = HouseType.Kutcha,
            CookingFuel = CookingFuel.Lpg, HasLpgConnection = true,
            Members =
            {
                Member("Gopal Jadhav", "गोपाळ जाधव", Gender.Male, new DateOnly(1981, 8, 2), RelationToHead.Self, MaritalStatus.Married, "Farmer"),
                Member("Sunanda Jadhav", "सुनंदा जाधव", Gender.Female, new DateOnly(1985, 4, 18), RelationToHead.Spouse, MaritalStatus.Married, "Homemaker"),
                Member("Akash Jadhav", "आकाश जाधव", Gender.Male, new DateOnly(2007, 9, 1), RelationToHead.Son, MaritalStatus.Unmarried, "Student", isStudent: true),
                Member("Pooja Jadhav", "पूजा जाधव", Gender.Female, new DateOnly(2010, 12, 11), RelationToHead.Daughter, MaritalStatus.Unmarried, "Student", isStudent: true),
                Member("Vitthal Jadhav", "विठ्ठल जाधव", Gender.Male, new DateOnly(1954, 1, 26), RelationToHead.Father, MaritalStatus.Widowed, null),
            },
        };

        // 3. Rameshwar Patil.
        var patil = new Household
        {
            VillageId = LocationSeed.ShivapurId, YojanaPatraNo = "YM-26-00420", CreatedByUserId = sahayakId,
            RationCardType = RationCardType.Yellow, HouseType = HouseType.Pucca,
            CookingFuel = CookingFuel.Lpg, HasLpgConnection = true,
            Members =
            {
                Member("Rameshwar Patil", "रामेश्वर पाटील", Gender.Male, new DateOnly(1974, 2, 14), RelationToHead.Self, MaritalStatus.Married, "Farmer"),
                Member("Kamal Patil", "कमल पाटील", Gender.Female, new DateOnly(1978, 7, 7), RelationToHead.Spouse, MaritalStatus.Married, "Farm labourer"),
                Member("Sachin Patil", "सचिन पाटील", Gender.Male, new DateOnly(2002, 5, 30), RelationToHead.Son, MaritalStatus.Unmarried, "Driver"),
            },
        };

        // 4. Anusaya Kale.
        var kale = new Household
        {
            VillageId = LocationSeed.ShivapurId, YojanaPatraNo = "YM-26-00421", CreatedByUserId = sahayakId,
            RationCardType = RationCardType.Antyodaya, HouseType = HouseType.Kutcha,
            CookingFuel = CookingFuel.Lpg, HasLpgConnection = true,
            Members =
            {
                Member("Anusaya Kale", "अनुसया काळे", Gender.Female, new DateOnly(1968, 11, 3), RelationToHead.Self, MaritalStatus.Widowed, "Farm labourer"),
                Member("Maruti Kale", "मारुती काळे", Gender.Male, new DateOnly(1996, 3, 22), RelationToHead.Son, MaritalStatus.Married, "Farm labourer"),
            },
        };

        return [shinde, jadhav, patil, kale];
    }
}
