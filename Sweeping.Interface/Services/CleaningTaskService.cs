using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sweeping.Application.Exceptions;
using Sweeping.Application.Services;
using Sweeping.Application.Services.Models;
using Sweeping.Domain.Entities;
using Sweeping.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace Sweeping.Infrastructure.Services;

public class CleaningTaskService : ICleaningTaskService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<CleaningTaskService> _logger;

    private static readonly Expression<Func<CleaningTask, CleaningTaskData>>
    ToCleaningTaskData = task => new CleaningTaskData(task.TaskId, task.HouseholdId, task.RoomId, task.Title, task.Description, task.CreatedByUserId, task.CreatedAt, task.UpdatedAt);

    public CleaningTaskService(ApplicationDbContext dbContext, ILogger<CleaningTaskService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CleaningTaskData>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.CleaningTasks
            .Where(task => !task.IsDeleted)
            .Select(ToCleaningTaskData)
            .ToListAsync(cancellationToken);
    }

    public async Task<CleaningTaskData?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CleaningTasks
            .Where(task => task.TaskId == taskId && !task.IsDeleted)
            .Select(ToCleaningTaskData)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CleaningTaskData>> GetByHouseholdAsync(Guid householdId, CancellationToken cancellationToken = default)
    {
         return await _dbContext.CleaningTasks
            .Where(task => task.HouseholdId == householdId && !task.IsDeleted)
            .Select(ToCleaningTaskData)
            .ToListAsync(cancellationToken);
    }

    public async Task<CleaningTaskData> CreateAsync(CleaningTaskInput input, CancellationToken cancellationToken = default)
    {
        ValidateInput(input);

        await ValidateReferencesAsync(input, cancellationToken);

        var task = new CleaningTask
        {
            TaskId = Guid.NewGuid(),
            HouseholdId = input.HouseholdId,
            RoomId = input.RoomId,
            Title = input.Title,
            Description = input.Description,
            CreatedByUserId = input.CreatedByUserId,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _dbContext.CleaningTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Cleaning task {TaskId} was created in household {HouseholdId}.", task.TaskId, task.HouseholdId);

        return ToData(task);
    }

    public async Task<bool> UpdateAsync(Guid taskId, CleaningTaskInput input, CancellationToken cancellationToken = default)
    {
        ValidateInput(taskId, input);

        var task = await _dbContext.CleaningTasks.SingleOrDefaultAsync(task => task.TaskId == taskId && !task.IsDeleted, cancellationToken);

        if (task is null)
        {
            return false;
        }

        if (task.HouseholdId != input.HouseholdId)
        {
            throw new AppValidationException("Can not change the household of a task.");
        }

        if (task.CreatedByUserId != input.CreatedByUserId)
        {
            throw new AppValidationException("Can not change the creator of a task.");
        }

        await ValidateReferencesAsync(input, cancellationToken);

        task.RoomId = input.RoomId;
        task.Title = input.Title;
        task.Description = input.Description;
        task.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Cleaning task {TaskId} was updated in household {HouseholdId}.", task.TaskId, task.HouseholdId);

        return true;
    }

    public async Task<bool> DeleteAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        var task = await _dbContext.CleaningTasks
            .SingleOrDefaultAsync(
                task =>
                    task.TaskId == taskId &&
                    !task.IsDeleted,
                cancellationToken);

        if (task is null)
        {
            return false;
        }

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Cleaning task {TaskId} was deleted from household {HouseholdId}.", task.TaskId, task.HouseholdId);

        return true;
    }

    private static void ValidateInput(Guid taskId, CleaningTaskInput input)
    {
        ValidateInput(input);

        if (taskId == Guid.Empty)
        {
            throw new AppValidationException("Task ID must not be empty.");
        }
    }

    private static void ValidateInput(CleaningTaskInput input)
    {
        if (input is null)
        {
            throw new AppValidationException("Input is required.");
        }

        if (input.HouseholdId == Guid.Empty)
        {
            throw new AppValidationException("The household identifier must not be empty.");
        }

        if (input.RoomId == Guid.Empty)
        {
            throw new AppValidationException("The room identifier must not be empty.");
        }

        if (input.CreatedByUserId == Guid.Empty)
        {
            throw new AppValidationException("The creator identifier must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new AppValidationException("The task title is required.");
        }

        if (input.Title.Length > 100)
        {
            throw new AppValidationException("The task title must not exceed 100 characters.");
        }

        if (input.Description is { Length: > 500 })
        {
            throw new AppValidationException("The task description must not exceed 500 characters.");
        }
    }

    private async Task ValidateReferencesAsync(CleaningTaskInput input, CancellationToken cancellationToken)
    {
        var roomExists = await _dbContext.Rooms.AnyAsync(
            room =>
                room.RoomId == input.RoomId &&
                room.HouseholdId == input.HouseholdId &&
                !room.IsDeleted &&
                room.Household != null &&
                !room.Household.IsDeleted,
            cancellationToken);

        if (!roomExists)
        {
            throw new AppValidationException("The room does not exist, is deleted, or does not belong to the specified household.");
        }

        var userExists = await _dbContext.Users.AnyAsync(user => user.Id == input.CreatedByUserId, cancellationToken);

        if (!userExists)
        {
            throw new AppValidationException("The user does not exist.");
        }
    }

    private static CleaningTaskData ToData(CleaningTask task)
    {
        return new CleaningTaskData(
            task.TaskId,
            task.HouseholdId,
            task.RoomId,
            task.Title,
            task.Description,
            task.CreatedByUserId,
            task.CreatedAt,
            task.UpdatedAt);
    }
}
