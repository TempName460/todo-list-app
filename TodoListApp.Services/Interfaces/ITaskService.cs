using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing tasks within a to-do list.
/// </summary>
public interface ITaskService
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
    /// Retrieves all tasks belonging to the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects.
    /// </returns>
    Task<IEnumerable<TaskM>> GetAllAsync(int todoListId);

    /// <summary>
    /// Retrieves a specific task by its identifier within the given to-do list.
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
    /// <param name="t">The task model with updated values.</param>
    /// <returns>
    /// <c>true</c> if the task was updated successfully; otherwise, <c>false</c>.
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
