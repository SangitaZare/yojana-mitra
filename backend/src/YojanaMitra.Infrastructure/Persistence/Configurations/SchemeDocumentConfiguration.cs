using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class SchemeDocumentConfiguration : IEntityTypeConfiguration<SchemeDocument>
{
    public void Configure(EntityTypeBuilder<SchemeDocument> builder)
    {
        builder.HasKey(sd => new { sd.SchemeId, sd.DocumentTypeId });

        builder.HasOne(sd => sd.Scheme).WithMany(s => s.Documents)
            .HasForeignKey(sd => sd.SchemeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(sd => sd.DocumentType).WithMany().HasForeignKey(sd => sd.DocumentTypeId);

        builder.HasData(SchemeSeed.SchemeDocuments);
    }
}
