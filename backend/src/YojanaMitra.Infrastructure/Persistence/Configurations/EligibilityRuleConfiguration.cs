using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class EligibilityRuleConfiguration : IEntityTypeConfiguration<EligibilityRule>
{
    public void Configure(EntityTypeBuilder<EligibilityRule> builder)
    {
        builder.Property(r => r.FactKey).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.Property(r => r.Value).HasMaxLength(200).IsRequired();
        builder.Property(r => r.ReasonEn).HasMaxLength(300).IsRequired();
        builder.Property(r => r.ReasonMr).HasMaxLength(300).IsRequired();
        builder.Property(r => r.ReasonHi).HasMaxLength(300).IsRequired();

        builder.HasIndex(r => r.SchemeId);

        builder.HasOne(r => r.Scheme).WithMany(s => s.Rules)
            .HasForeignKey(r => r.SchemeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(r => r.Fact).WithMany().HasForeignKey(r => r.FactKey);

        builder.HasData(EligibilityRuleSeed.Rules);
    }
}
