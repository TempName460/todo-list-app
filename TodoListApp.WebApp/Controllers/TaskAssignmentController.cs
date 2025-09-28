using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Helpers;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// MVC controller for managing task assignments in the WebApp.
/// Provides actions for viewing, assigning, removing, and updating task statuses for users.
/// </summary>
public class TaskAssignmentController : Controller
{
    private readonly ITaskAssignmentWebApiService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskAssignmentController"/> class.
    /// </summary>
    /// <param name="service">The task assignment web API service.</param>
    public TaskAssignmentController(ITaskAssignmentWebApiService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Displays a paginated list of tasks assigned to a specific user.
    /// </summary>
    /// <param name="userId">The ID of the user whose assigned tasks to view.</param>
    /// <param name="isCompleted">Optional filter by completion status.</param>
    /// <param name="sortBy">Optional sorting criteria (e.g., Title, DueDate).</param>
    /// <param name="pageNum">The page number to display (default is 1).</param>
    /// <param name="pageSize">The number of tasks per page (default is 5).</param>
    /// <returns>The <see cref="IActionResult"/> representing the assigned task list view.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(string userId, bool? isCompleted, string? sortBy, int pageNum = 1, int pageSize = 5)
    {
        var models = await this.service.GetAllAsync(userId, isCompleted, sortBy, pageNum, pageSize);

        var result = TodoListMapper.ToPaginatedAssignedTaskViewModel(models, userId, isCompleted, sortBy, pageNum, pageSize);

        return this.View(result);
    }

    /// <summary>
    /// Assigns a task to a user.
    /// </summary>
    /// <param name="taskId">The ID of the task to assign.</param>
    /// <param name="userId">The ID of the user receiving the task.</param>
    /// <returns>Redirects back to the <see cref="Index"/> view for the user.</returns>
    [HttpPost]
    public async Task<IActionResult> Assign(int taskId, string userId)
    {
        _ = await this.service.AssignTaskAsync(taskId, userId);
        return this.RedirectToAction(nameof(this.Index), new { userId });
    }

    /// <summary>
    /// Removes a task assignment from a user.
    /// </summary>
    /// <param name="taskId">The ID of the task to remove.</param>
    /// <param name="userId">The ID of the user whose assignment is being removed.</param>
    /// <returns>Redirects back to the <see cref="Index"/> view for the user.</returns>
    [HttpPost]
    public async Task<IActionResult> Remove(int taskId, string userId)
    {
        _ = await this.service.RemoveAsync(taskId, userId);
        return this.RedirectToAction(nameof(this.Index), new { userId });
    }

    /// <summary>
    /// Updates the completion status of a task assigned to a user.
    /// </summary>
    /// <param name="userId">The ID of the user whose task status is being updated.</param>
    /// <param name="taskId">The ID of the task to update.</param>
    /// <param name="isCompleted">The new completion status.</param>
    /// <returns>Redirects back to the <see cref="Index"/> view for the user.</returns>
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(string userId, int taskId, bool isCompleted)
    {
        _ = await this.service.UpdateTaskStatusAsync(taskId, userId, isCompleted);
        return this.RedirectToAction(nameof(this.Index), new { userId });
    }
}
