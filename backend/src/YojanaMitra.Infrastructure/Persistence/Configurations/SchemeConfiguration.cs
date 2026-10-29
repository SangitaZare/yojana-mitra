using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class SchemeConfiguration : IEntityTypeConfiguration<Scheme>
{
    public void Configure(EntityTypeBuilder<Scheme> builder)
    {
        builder.Property(s => s.Code).HasMaxLength(50).IsUnicode(false).IsRequired();
        builder.Property(s => s.NameEn).HasMaxLength(200).IsRequired();
        builder.Property(s => s.NameMr).HasMaxLength(200).IsRequired();
        builder.Property(s => s.NameHi).HasMaxLength(200).IsRequired();
        builder.Property(s => s.BenefitEn).HasMaxLength(300).IsRequired();
        builder.Property(s => s.BenefitMr).HasMaxLength(300).IsRequired();
        builder.Property(s => s.BenefitHi).HasMaxLength(300).IsRequired();
        builder.Property(s => s.OfficialUrl).HasMaxLength(500);
        builder.Property(s => s.SourceUrl).HasMaxLength(500);

        builder.HasIndex(s => s.Code).IsUnique();

        builder.HasOne(s => s.LastVerifiedByUser).WithMany().HasForeignKey(s => s.LastVerifiedByUserId);

        builder.HasData(SchemeSeed.Schemes);
    }
}
