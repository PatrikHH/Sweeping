using System.ComponentModel.DataAnnotations;

namespace Sweeping.Domain.Entities;

public class Household
{
    public Guid HouseholdId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public Guid CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public ICollection<HouseholdMember> Members { get; set; } = [];

    public ICollection<Room> Rooms { get; set; } = [];
}
