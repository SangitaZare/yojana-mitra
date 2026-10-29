using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class TalukaConfiguration : IEntityTypeConfiguration<Taluka>
{
    public void Configure(EntityTypeBuilder<Taluka> builder)
    {
        builder.Property(t => t.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(t => t.NameMr).HasMaxLength(100).IsRequired();

        builder.HasOne(t => t.District).WithMany(d => d.Talukas).HasForeignKey(t => t.DistrictId);

        builder.HasData(LocationSeed.Talukas);
    }
}
