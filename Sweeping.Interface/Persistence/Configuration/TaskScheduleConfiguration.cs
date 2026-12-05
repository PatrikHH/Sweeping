using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sweeping.Domain.Entities;

namespace Sweeping.Infrastructure.Persistence.Configuration;

public class TaskScheduleConfiguration : IEntityTypeConfiguration<TaskSchedule>
{
    public void Configure(EntityTypeBuilder<TaskSchedule> builder)
    {
        builder.HasKey(x => x.TaskScheduleId);
        builder.HasIndex(x => x.TaskId).IsUnique();
        builder.Property(x => x.HouseholdId).IsRequired();
        builder.Property(x => x.TaskId).IsRequired();
        builder.Property(x => x.IsRecurring).IsRequired();
        builder.Property(x => x.RecurrenceType).IsRequired(false);
        builder.Property(x => x.IntervalDays).IsRequired(false);
        builder.Property(x => x.NextDueDate).IsRequired(false);
        builder.Property(x => x.LastCompletedAt).IsRequired(false);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired(false); 
        builder.HasOne(x => x.Task).WithOne(x => x.Schedule).HasForeignKey<TaskSchedule>(x => new
        {
            x.TaskId,
            x.HouseholdId
        }).HasPrincipalKey<CleaningTask>(x => new
        {
            x.TaskId,
            x.HouseholdId
        }).OnDelete(DeleteBehavior.Cascade);
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_TaskSchedules_Recurrence",
            """
            (
                "IsRecurring" = FALSE
                AND "RecurrenceType" IS NULL
                AND "IntervalDays" IS NULL
            )
            OR
            (
                "IsRecurring" = TRUE
                AND "RecurrenceType" IN (1, 2)
                AND "IntervalDays" IS NULL
            )
            OR
            (
                "IsRecurring" = TRUE
                AND "RecurrenceType" = 3
                AND "IntervalDays" > 0
            )
            """));
    }
}
