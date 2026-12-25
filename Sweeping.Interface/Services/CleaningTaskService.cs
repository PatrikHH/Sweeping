using Microsoft.EntityFrameworkCore;
using Sweeping.Application.Services;
using Sweeping.Application.Services.Models;

namespace Sweeping.Infrastructure.Services;

public class CleaningTaskService : ICleaningTaskService
{
    public async Task<CleaningTaskData?> GetByIdAsync(
    Guid taskId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.CleaningTasks
            .AsNoTracking()
            .Where(task =>
                task.TaskId == taskId &&
                !task.IsDeleted)
            .Select(task => new CleaningTaskData(
                task.TaskId,
                task.HouseholdId,
                task.RoomId,
                task.Title,
                task.Description,
                task.CreatedByUserId,
                task.CreatedAt,
                task.UpdatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
