using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Mobile).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();

        builder.HasIndex(u => u.Mobile).IsUnique();
    }
}
