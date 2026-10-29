using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People", t =>
        {
            // Privacy rule enforced by the database itself: only exactly 4 digits can ever be stored.
            t.HasCheckConstraint("CK_People_AadhaarLast4",
                "[AadhaarLast4] IS NULL OR (LEN([AadhaarLast4]) = 4 AND [AadhaarLast4] NOT LIKE '%[^0-9]%')");
        });

        builder.Property(p => p.FullNameEn).HasMaxLength(150).IsRequired();
        builder.Property(p => p.FullNameMr).HasMaxLength(150);
        builder.Property(p => p.Occupation).HasMaxLength(100);
        builder.Property(p => p.AadhaarLast4).HasMaxLength(4).IsFixedLength().IsUnicode(false);
        builder.Property(p => p.Mobile).HasMaxLength(10).IsUnicode(false);

        builder.HasIndex(p => p.FullNameEn);

        // Exactly one (non-deleted) head per household.
        builder.HasIndex(p => p.HouseholdId)
            .IsUnique()
            .HasFilter("[IsHead] = 1 AND [IsDeleted] = 0")
            .HasDatabaseName("UX_People_OneHeadPerHousehold");

        builder.HasOne(p => p.Household).WithMany(h => h.Members).HasForeignKey(p => p.HouseholdId);

        // Hidden when the person is deleted, or when their whole household is deleted.
        builder.HasQueryFilter(p => !p.IsDeleted && !p.Household.IsDeleted);
    }
}
