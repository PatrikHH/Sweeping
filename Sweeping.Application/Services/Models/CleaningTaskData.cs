namespace Sweeping.Application.Services.Models;

public sealed record CleaningTaskData(Guid TaskId, Guid HouseholdId, Guid RoomId, string Title, string? Description, Guid CreatedByUserId, DateTime CreatedAt, DateTime? UpdatedAt);
