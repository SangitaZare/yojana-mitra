using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class PersonDocumentConfiguration : IEntityTypeConfiguration<PersonDocument>
{
    public void Configure(EntityTypeBuilder<PersonDocument> builder)
    {
        builder.Property(d => d.StoredFileKey).HasMaxLength(200).IsUnicode(false).IsRequired();
        builder.Property(d => d.ContentType).HasMaxLength(100).IsUnicode(false).IsRequired();
        builder.Property(d => d.RejectionReason).HasMaxLength(300);

        // The verification queue lists documents waiting for review, oldest first.
        builder.HasIndex(d => new { d.Status, d.CreatedAtUtc });

        builder.HasOne(d => d.Person).WithMany(p => p.Documents).HasForeignKey(d => d.PersonId);
        builder.HasOne(d => d.DocumentType).WithMany().HasForeignKey(d => d.DocumentTypeId);
        builder.HasOne(d => d.UploadedByUser).WithMany().HasForeignKey(d => d.UploadedByUserId);
        builder.HasOne(d => d.VerifiedByUser).WithMany().HasForeignKey(d => d.VerifiedByUserId);
    }
}
