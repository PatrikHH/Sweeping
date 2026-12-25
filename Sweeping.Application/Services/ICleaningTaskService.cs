using Sweeping.Application.Services.Models;

namespace Sweeping.Application.Services;

public interface ICleaningTaskService
{
    Task<IReadOnlyList<CleaningTaskData>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CleaningTaskData?> GetByIdAsync( Guid taskId, CancellationToken cancellationToken = default);

    Task<CleaningTaskData> CreateAsync(CleaningTaskInput input, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Guid taskId,CleaningTaskInput input, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid taskId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CleaningTaskData>> GetByHouseholdAsync(Guid householdId, CancellationToken cancellationToken = default);

}
