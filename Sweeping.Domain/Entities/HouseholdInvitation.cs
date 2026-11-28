
using Sweeping.Domain.Enums;

namespace Sweeping.Domain.Entities;

public class HouseholdInvitation
{
    public Guid InvitationId { get; set; }

    public Guid HouseholdId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string TokenHash { get; set; } = string.Empty;

    public Guid InvitedByUserId { get; set; }

    public HouseholdRole Role { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public InvitationStatus Status { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public Household Household { get; set; } = null!;
}
