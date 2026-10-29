using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.Property(d => d.NameEn).HasMaxLength(100).IsRequired();
        builder.Property(d => d.NameMr).HasMaxLength(100).IsRequired();

        builder.HasData(LocationSeed.Districts);
    }
}
