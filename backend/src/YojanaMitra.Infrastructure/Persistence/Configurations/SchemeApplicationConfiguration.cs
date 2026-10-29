using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class SchemeApplicationConfiguration : IEntityTypeConfiguration<SchemeApplication>
{
    public void Configure(EntityTypeBuilder<SchemeApplication> builder)
    {
        builder.ToTable("Applications");

        builder.Property(a => a.Number).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(a => a.OfficialReferenceNo).HasMaxLength(100);
        builder.Property(a => a.RowVersion).IsRowVersion();

        builder.HasIndex(a => a.Number).IsUnique();
        builder.HasIndex(a => new { a.Status, a.CreatedAtUtc });
        builder.HasIndex(a => a.SchemeId);

        builder.HasOne(a => a.Person).WithMany(p => p.Applications).HasForeignKey(a => a.PersonId);
        builder.HasOne(a => a.Scheme).WithMany().HasForeignKey(a => a.SchemeId);
        builder.HasOne(a => a.CreatedByUser).WithMany().HasForeignKey(a => a.CreatedByUserId);
    }
}
