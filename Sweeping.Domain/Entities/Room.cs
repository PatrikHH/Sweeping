using System.ComponentModel.DataAnnotations;

namespace Sweeping.Domain.Entities;
public class Room
{
    public Guid RoomId { get; set; }

    public Guid HouseholdId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public Household? Household { get; set; } = null;

    public ICollection<CleaningTask> Tasks { get; set; } = [];
}
