using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class HouseholdFactConfiguration : IEntityTypeConfiguration<HouseholdFact>
{
    public void Configure(EntityTypeBuilder<HouseholdFact> builder)
    {
        builder.HasKey(f => new { f.HouseholdId, f.FactKey });

        builder.Property(f => f.FactKey).HasMaxLength(64).IsUnicode(false);
        builder.Property(f => f.Value).HasMaxLength(200).IsRequired();

        builder.HasOne(f => f.Household).WithMany(h => h.Facts)
            .HasForeignKey(f => f.HouseholdId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<FactDefinition>().WithMany().HasForeignKey(f => f.FactKey);
    }
}
