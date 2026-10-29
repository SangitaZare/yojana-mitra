using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class FactDefinitionConfiguration : IEntityTypeConfiguration<FactDefinition>
{
    public void Configure(EntityTypeBuilder<FactDefinition> builder)
    {
        builder.HasKey(f => f.Key);

        builder.Property(f => f.Key).HasMaxLength(64).IsUnicode(false);
        builder.Property(f => f.QuestionEn).HasMaxLength(400).IsRequired();
        builder.Property(f => f.QuestionMr).HasMaxLength(400).IsRequired();
        builder.Property(f => f.QuestionHi).HasMaxLength(400).IsRequired();
        builder.Property(f => f.OptionsJson).HasMaxLength(1000);

        builder.HasData(FactDefinitionSeed.FactDefinitions);
    }
}
