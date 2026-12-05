using System.ComponentModel.DataAnnotations;

namespace Sweeping.Domain.Entities;
public class CleaningTask
{
    public Guid TaskId { get; set; }

    public Guid HouseholdId { get; set; }

    public Guid RoomId { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public Guid CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public Room? Room { get; set; } = null;

    public Household? Household { get; set; } = null;

    public TaskSchedule? Schedule { get; set; } = null;

    public ICollection<TaskCompletion> Completions { get; set; } = [];
}
