using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class VillageConfiguration : IEntityTypeConfiguration<Village>
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        builder.Property(v => v.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(v => v.NameMr).HasMaxLength(100).IsRequired();

        builder.HasOne(v => v.Taluka).WithMany(t => t.Villages).HasForeignKey(v => v.TalukaId);

        builder.HasData(LocationSeed.Villages);
    }
}
