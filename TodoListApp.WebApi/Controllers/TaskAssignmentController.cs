using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for assigning tasks to users, retrieving their assigned tasks,
/// updating task statuses, and removing assignments.
/// </summary>
[Route("api/User/{userId}/AssignedTask")]
[ApiController]
public class TaskAssignmentController : ControllerBase
{
    private readonly ITaskAssignmentService service;
    private readonly ILogger<TaskAssignmentController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskAssignmentController"/> class.
    /// </summary>
    /// <param name="service">The service used to manage task assignments.</param>
    /// <param name="logger">The logger used for logging warnings and errors.</param>
    public TaskAssignmentController(ITaskAssignmentService service, ILogger<TaskAssignmentController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Assigns a task to a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to assign.</param>
    /// <param name="userId">The identifier of the user to whom the task is assigned.</param>
    /// <returns>
    /// An <see cref="OkObjectResult"/> containing the created task assignment
    /// or <see cref="BadRequestObjectResult"/> if conversion fails.
    /// </returns>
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

    /// <summary>
    /// Retrieves all tasks assigned to a specific user with optional filtering, sorting, and pagination.
    /// </summary>
    /// <param name="userId">The identifier of the user whose tasks are being retrieved.</param>
    /// <param name="isCompleted">Optional filter by completion status.</param>
    /// <param name="sortBy">Optional sorting field ("TITLE", "DUEDATE").</param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>
    /// A paginated list of <see cref="TaskModel"/> objects assigned to the user.
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedModel<TaskModel>>> GetAll(string userId, [FromQuery] bool? isCompleted, [FromQuery] string? sortBy, [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
    {
        try
        {
            if (pageNum <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size can not be lower than zero.");
            }

            var lists = await this.service.GetAllAsync(userId, isCompleted, sortBy);
            var totalCount = lists.Count();

            var pagedList = lists
                .Skip((pageNum - 1) * pageSize)
                .Take(pageSize)
                .Select(list => TodoListMapperApi.ToModelFromApiModel(list))
                .ToList();

            var result = TodoListMapperApi.CreatePaginatedReponse(pagedList, totalCount, pageSize, pageNum);

            return this.Ok(result);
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

    /// <summary>
    /// Removes a task assignment for a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to unassign.</param>
    /// <param name="userId">The identifier of the user whose assignment is being removed.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if successfully removed;
    /// <see cref="NotFoundResult"/> if no matching assignment is found.
    /// </returns>
    [HttpDelete("{taskId}")]
    public async Task<IActionResult> RemoveAssignment(int taskId, string userId)
    {
        try
        {
            var removed = await this.service.RemoveAsync(taskId, userId);
            return removed ? this.NoContent() : this.NotFound();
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

    /// <summary>
    /// Updates the completion status of a task assigned to a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="userId">The identifier of the user assigned to the task.</param>
    /// <param name="model">The update model containing the new completion status.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if the update succeeded;
    /// <see cref="NotFoundResult"/> if no matching assignment is found.
    /// </returns>
    [HttpPut("{taskId}/Status")]
    public async Task<IActionResult> UpdateTaskStatus(int taskId, string userId, TaskStatusUpdateModel model)
    {
        try
        {
            var updated = await this.service.UpdateTaskStatusAsync(taskId, userId, model.IsComplete);
            return updated ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while updating a task");
            throw;
        }
    }
}
