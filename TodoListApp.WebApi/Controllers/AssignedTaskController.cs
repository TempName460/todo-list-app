using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Helpers;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers;

[Route("api/users/{userId}/tasks")]
[ApiController]
public class AssignedTaskController : ControllerBase
{
    private readonly ITaskAssignmentService service;
    private readonly ILogger<AssignedTaskController> logger;

    public AssignedTaskController(ITaskAssignmentService service, ILogger<AssignedTaskController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> AssignTask(int taskId, string userId)
    {
        try
        {
            var model = await this.service.AssignTaskAsync(taskId, userId);
            return this.Ok(model);
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while assigning a task");
            throw;
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetAll(string userId, [FromQuery] bool? isCompleted, [FromQuery] string? sortBy)
    {
        try
        {
            var models = await this.service.GetAllAsync(userId, isCompleted, sortBy);
            return this.Ok(models.Select(t => TodoListMapperApi.ToModelFromApiModel(t)));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while assigning a task");
            throw;
        }
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> RemoveAssignment(int taskId, string userId)
    {
        try
        {
            var removed = await this.service.RemoveAsync(taskId, userId);
            return removed ? this.NoContent() : this.NotFound();
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while assigning a task");
            throw;
        }
    }

    [HttpPut("{taskId}/status")]
    public async Task<IActionResult> UpdateTaskStatus(int taskId, string userId, TaskStatusUpdateModel model)
    {
        try
        {
            var updated = await this.service.UpdateTaskStatusAsync(taskId, userId, model.IsComplete);
            return updated ? this.NoContent() : this.NotFound();
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while assigning a task");
            throw;
        }
    }
}
