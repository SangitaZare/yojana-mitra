using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.Property(p => p.Code).HasMaxLength(50).IsUnicode(false).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(200).IsRequired();
        builder.HasIndex(p => p.Code).IsUnique();

        builder.HasData(IdentitySeed.Permissions);
    }
}
