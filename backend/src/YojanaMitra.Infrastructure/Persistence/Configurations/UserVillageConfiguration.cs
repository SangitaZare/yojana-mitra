using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class UserVillageConfiguration : IEntityTypeConfiguration<UserVillage>
{
    public void Configure(EntityTypeBuilder<UserVillage> builder)
    {
        builder.HasKey(uv => new { uv.UserId, uv.VillageId });

        builder.HasOne(uv => uv.User).WithMany(u => u.UserVillages)
            .HasForeignKey(uv => uv.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(uv => uv.Village).WithMany()
            .HasForeignKey(uv => uv.VillageId);
    }
}
