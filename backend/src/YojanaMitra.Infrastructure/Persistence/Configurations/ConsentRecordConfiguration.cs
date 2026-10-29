using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class ConsentRecordConfiguration : IEntityTypeConfiguration<ConsentRecord>
{
    public void Configure(EntityTypeBuilder<ConsentRecord> builder)
    {
        builder.HasOne(c => c.Person).WithMany(p => p.Consents).HasForeignKey(c => c.PersonId);
        builder.HasOne(c => c.CollectedByUser).WithMany().HasForeignKey(c => c.CollectedByUserId);
    }
}
