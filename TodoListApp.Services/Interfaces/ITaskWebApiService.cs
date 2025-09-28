using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing tasks within a to-do list through a Web API,
/// including support for pagination.
/// </summary>
public interface ITaskWebApiService
{
    /// <summary>
    /// Adds a new task to the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list the task belongs to.</param>
    /// <param name="t">The task model to add.</param>
    /// <returns>
    /// A <see cref="TaskM"/> object representing the newly added task.
    /// </returns>
    Task<TaskM> AddAsync(int todoListId, TaskM t);

    /// <summary>
    /// Retrieves all tasks for the specified to-do list with pagination.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="pageNum">The page number to retrieve.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <returns>
    /// A <see cref="Paginated{T}"/> collection of <see cref="TaskM"/> objects.
    /// </returns>
    Task<Paginated<TaskM>> GetAllAsync(int todoListId, int pageNum, int pageSize);

    /// <summary>
    /// Retrieves a task by its identifier within the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task.</param>
    /// <returns>
    /// A <see cref="TaskM"/> object if found; otherwise, <c>null</c>.
    /// </returns>
    Task<TaskM?> GetByIdAsync(int todoListId, int id);

    /// <summary>
    /// Updates an existing task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="t">The task model containing updated values.</param>
    /// <returns>
    /// <c>true</c> if the update succeeded; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> UpdateAsync(int todoListId, TaskM t);

    /// <summary>
    /// Deletes a task by its identifier from the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>
    /// <c>true</c> if the task was deleted successfully; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> DeleteAsync(int todoListId, int id);
}
