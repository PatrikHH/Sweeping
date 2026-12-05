using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sweeping.Domain.Entities;

namespace Sweeping.Infrastructure.Persistence.Configuration;

public class CleaningTaskConfiguration : IEntityTypeConfiguration<CleaningTask>
{
    public void Configure(EntityTypeBuilder<CleaningTask> builder)
    {
        builder.HasKey(x => x.TaskId);
        builder.Property(x => x.HouseholdId).IsRequired();
        builder.Property(x => x.RoomId).IsRequired();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.CreatedByUserId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired(false);
        builder.HasOne(x => x.Household).WithMany().HasForeignKey(x => x.HouseholdId).OnDelete(DeleteBehavior.Cascade);
        builder.HasAlternateKey(x => new
        {
            x.TaskId,
            x.HouseholdId
        });
        builder.HasOne(x => x.Room).WithMany(x => x.Tasks).HasForeignKey(x => new
        {
            x.RoomId,
            x.HouseholdId
        }).HasPrincipalKey(x => new
        {
            x.RoomId,
            x.HouseholdId
        }).OnDelete(DeleteBehavior.Restrict);
    }
}
