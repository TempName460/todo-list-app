using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing task assignments through a Web API,
/// including support for pagination, filtering, and sorting.
/// </summary>
public interface ITaskAssignmentWebApiService
{
    /// <summary>
    /// Assigns a task to a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to assign.</param>
    /// <param name="userId">The identifier of the user receiving the assignment.</param>
    /// <returns>
    /// A <see cref="TaskAssignment"/> object representing the created assignment.
    /// </returns>
    Task<TaskAssignment> AssignTaskAsync(int taskId, string userId);

    /// <summary>
    /// Retrieves all tasks assigned to a given user with optional filtering, sorting, and pagination.
    /// </summary>
    /// <param name="userId">The identifier of the user whose tasks are being retrieved.</param>
    /// <param name="isCompleted">
    /// Optional filter for completion status:
    /// <c>true</c> for completed tasks, <c>false</c> for active tasks, or <c>null</c> for all tasks.
    /// </param>
    /// <param name="sortBy">
    /// Optional sorting criteria: "TITLE", "DUEDATE", or null (default: by Id).
    /// </param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>
    /// A <see cref="Paginated{T}"/> collection of <see cref="TaskM"/> objects assigned to the user.
    /// </returns>
    Task<Paginated<TaskM>> GetAllAsync(string userId, bool? isCompleted = null, string? sortBy = null, int pageNum = 1, int pageSize = 5);

    /// <summary>
    /// Updates the completion status of a task assigned to a user.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="userId">The identifier of the user assigned to the task.</param>
    /// <param name="isCompleted">The new completion status of the task.</param>
    /// <returns>
    /// <c>true</c> if the update succeeded; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> UpdateTaskStatusAsync(int taskId, string userId, bool isCompleted);

    /// <summary>
    /// Removes a task assignment from a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to unassign.</param>
    /// <param name="userId">The identifier of the user to unassign from the task.</param>
    /// <returns>
    /// <c>true</c> if the assignment was successfully removed; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> RemoveAsync(int taskId, string userId);
}
