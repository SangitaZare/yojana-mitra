using Microsoft.EntityFrameworkCore;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Abstractions;

/// <summary>
/// What handlers need from the database. Implemented by YojanaMitraDbContext in Infrastructure,
/// so the Application layer never depends on Infrastructure. New tables are added here as features need them.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<UserVillage> UserVillages { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Village> Villages { get; }
    DbSet<Household> Households { get; }
    DbSet<Person> People { get; }
    DbSet<ConsentRecord> ConsentRecords { get; }
    DbSet<Scheme> Schemes { get; }
    DbSet<DocumentType> DocumentTypes { get; }
    DbSet<PersonDocument> PersonDocuments { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
