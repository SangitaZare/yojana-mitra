using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence;

public class YojanaMitraDbContext : DbContext, IApplicationDbContext
{
    public YojanaMitraDbContext(DbContextOptions<YojanaMitraDbContext> options) : base(options)
    {
        // Let AuditableEntityInterceptor turn deletes into soft deletes before EF processes
        // cascades; otherwise removing a household with loaded members throws.
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.OnSaveChanges;
        ChangeTracker.DeleteOrphansTiming = CascadeTiming.OnSaveChanges;
    }

    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserVillage> UserVillages => Set<UserVillage>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Locations
    public DbSet<District> Districts => Set<District>();
    public DbSet<Taluka> Talukas => Set<Taluka>();
    public DbSet<Village> Villages => Set<Village>();

    // Families
    public DbSet<Household> Households => Set<Household>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();
    public DbSet<PersonFact> PersonFacts => Set<PersonFact>();
    public DbSet<HouseholdFact> HouseholdFacts => Set<HouseholdFact>();

    // Schemes and rules
    public DbSet<Scheme> Schemes => Set<Scheme>();
    public DbSet<FactDefinition> FactDefinitions => Set<FactDefinition>();
    public DbSet<EligibilityRule> EligibilityRules => Set<EligibilityRule>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<SchemeDocument> SchemeDocuments => Set<SchemeDocument>();

    // Checks, documents, applications
    public DbSet<EligibilityCheck> EligibilityChecks => Set<EligibilityCheck>();
    public DbSet<EligibilityResult> EligibilityResults => Set<EligibilityResult>();
    public DbSet<PersonDocument> PersonDocuments => Set<PersonDocument>();
    public DbSet<SchemeApplication> Applications => Set<SchemeApplication>();
    public DbSet<ApplicationStatusHistory> ApplicationStatusHistory => Set<ApplicationStatusHistory>();
    public DbSet<FollowUpTask> FollowUpTasks => Set<FollowUpTask>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Intended: when a person or household is soft-deleted, their facts, documents and
        // applications are hidden too, so EF's warning about filtered required navigations is expected.
        optionsBuilder.ConfigureWarnings(w =>
            w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Store every enum as readable text ("Yellow", not 2).
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(30);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(YojanaMitraDbContext).Assembly);

        // Yojana Patra numbers. Seeded sample families use 418–421, so new ones start at 422.
        modelBuilder.HasSequence<int>(YojanaPatraNumberGenerator.SequenceName).StartsAt(422).IncrementsBy(1);

        // No cascade delete unless a configuration asked for it explicitly (true child rows such as
        // a scheme's rules). Otherwise deleting a user would silently delete every household they
        // created, and SQL Server rejects tables with "multiple cascade paths".
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            if (((IConventionForeignKey)foreignKey).GetDeleteBehaviorConfigurationSource() != ConfigurationSource.Explicit)
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
