using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class HouseholdConfiguration : IEntityTypeConfiguration<Household>
{
    public void Configure(EntityTypeBuilder<Household> builder)
    {
        builder.Property(h => h.YojanaPatraNo).HasMaxLength(20).IsUnicode(false).IsRequired();

        builder.HasIndex(h => h.YojanaPatraNo).IsUnique();
        builder.HasIndex(h => h.VillageId);

        builder.HasOne(h => h.Village).WithMany(v => v.Households).HasForeignKey(h => h.VillageId);
        builder.HasOne(h => h.CreatedByUser).WithMany().HasForeignKey(h => h.CreatedByUserId);

        // Soft delete: normal queries never see deleted households.
        builder.HasQueryFilter(h => !h.IsDeleted);
    }
}
