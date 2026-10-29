using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class PersonFactConfiguration : IEntityTypeConfiguration<PersonFact>
{
    public void Configure(EntityTypeBuilder<PersonFact> builder)
    {
        builder.HasKey(f => new { f.PersonId, f.FactKey });

        builder.Property(f => f.FactKey).HasMaxLength(64).IsUnicode(false);
        builder.Property(f => f.Value).HasMaxLength(200).IsRequired();

        builder.HasOne(f => f.Person).WithMany(p => p.Facts)
            .HasForeignKey(f => f.PersonId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<FactDefinition>().WithMany().HasForeignKey(f => f.FactKey);
    }
}
