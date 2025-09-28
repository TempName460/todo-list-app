using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing to-do lists,
/// including creation, retrieval, updating, and deletion.
/// </summary>
public interface ITodoListService
{
    /// <summary>
    /// Adds a new to-do list.
    /// </summary>
    /// <param name="t">The to-do list model to add.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object representing the newly added to-do list.
    /// </returns>
    Task<TodoList> AddAsync(TodoList t);

    /// <summary>
    /// Retrieves all to-do lists.
    /// </summary>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TodoList"/> objects.
    /// </returns>
    Task<IEnumerable<TodoList>> GetAllAsync();

    /// <summary>
    /// Retrieves a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object if found; otherwise, <c>null</c>.
    /// </returns>
    Task<TodoList?> GetByIdAsync(int id);

    /// <summary>
    /// Updates an existing to-do list.
    /// </summary>
    /// <param name="t">The to-do list model containing updated values.</param>
    /// <returns>
    /// <c>true</c> if the update succeeded; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> UpdateAsync(TodoList t);

    /// <summary>
    /// Deletes a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>
    /// <c>true</c> if the to-do list was deleted successfully; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> DeleteAsync(int id);
}
