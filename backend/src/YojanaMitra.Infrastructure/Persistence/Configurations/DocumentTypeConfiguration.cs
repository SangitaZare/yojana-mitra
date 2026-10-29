using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        builder.Property(d => d.Code).HasMaxLength(50).IsUnicode(false).IsRequired();
        builder.Property(d => d.NameEn).HasMaxLength(150).IsRequired();
        builder.Property(d => d.NameMr).HasMaxLength(150).IsRequired();
        builder.Property(d => d.NameHi).HasMaxLength(150).IsRequired();
        builder.Property(d => d.HowToGetEn).HasMaxLength(300).IsRequired();
        builder.Property(d => d.HowToGetMr).HasMaxLength(300).IsRequired();
        builder.Property(d => d.HowToGetHi).HasMaxLength(300).IsRequired();
        builder.Property(d => d.HelpUrl).HasMaxLength(500);

        builder.HasIndex(d => d.Code).IsUnique();

        builder.HasData(DocumentTypeSeed.DocumentTypes);
    }
}
