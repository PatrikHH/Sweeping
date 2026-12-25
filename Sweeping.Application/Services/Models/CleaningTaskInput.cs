namespace Sweeping.Application.Services.Models;

public sealed record CleaningTaskInput(Guid HouseholdId, Guid RoomId, string Title, string? Description, Guid CreatedByUserId);
