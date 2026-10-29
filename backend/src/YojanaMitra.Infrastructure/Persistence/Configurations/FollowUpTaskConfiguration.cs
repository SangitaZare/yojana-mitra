using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Configurations;

public class FollowUpTaskConfiguration : IEntityTypeConfiguration<FollowUpTask>
{
    public void Configure(EntityTypeBuilder<FollowUpTask> builder)
    {
        builder.Property(t => t.Title).HasMaxLength(200).IsRequired();

        // The dashboard asks: "my open tasks, by due date".
        builder.HasIndex(t => new { t.AssignedToUserId, t.IsDone, t.DueDate });

        builder.HasOne(t => t.AssignedToUser).WithMany().HasForeignKey(t => t.AssignedToUserId);
        builder.HasOne(t => t.Person).WithMany().HasForeignKey(t => t.PersonId);
        builder.HasOne(t => t.Application).WithMany().HasForeignKey(t => t.ApplicationId);
    }
}
