using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sweeping.Domain.Entities;

namespace Sweeping.Infrastructure.Persistence.Configuration;

public class TaskCompletionConfiguration : IEntityTypeConfiguration<TaskCompletion>
{
    public void Configure(EntityTypeBuilder<TaskCompletion> builder)
    {
        builder.HasKey(x => x.CompletionId);

        builder.Property(x => x.HouseholdId).IsRequired();
        builder.Property(x => x.TaskId).IsRequired();
        builder.Property(x => x.CompletedByUserId).IsRequired();
        builder.Property(x => x.CompletedAt).IsRequired();
        builder.Property(x => x.Note).HasMaxLength(500);
        builder.HasOne(x => x.Task).WithMany(x => x.Completions).HasForeignKey(x => new
        {
            x.TaskId,
            x.HouseholdId
        }).HasPrincipalKey(x => new
        {
            x.TaskId,
            x.HouseholdId
        }).OnDelete(DeleteBehavior.Cascade);
    }
}
