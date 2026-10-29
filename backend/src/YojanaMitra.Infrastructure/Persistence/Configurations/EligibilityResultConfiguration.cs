using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class EligibilityResultConfiguration : IEntityTypeConfiguration<EligibilityResult>
{
    public void Configure(EntityTypeBuilder<EligibilityResult> builder)
    {
        builder.HasKey(r => new { r.CheckId, r.SchemeId });

        builder.HasOne(r => r.Check).WithMany(c => c.Results)
            .HasForeignKey(r => r.CheckId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(r => r.Scheme).WithMany().HasForeignKey(r => r.SchemeId);
    }
}
