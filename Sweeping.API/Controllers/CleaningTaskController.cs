using Microsoft.AspNetCore.Mvc;
using Sweeping.Application.Services;
using Sweeping.Application.Services.Models;

namespace Sweeping.API.Controllers;

public class CleaningTaskController : ControllerBase
{
    private readonly ICleaningTaskService _taskService;

    public CleaningTaskController(ICleaningTaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CleaningTaskData>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var task = await _taskService.GetByIdAsync(id,cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }
}
