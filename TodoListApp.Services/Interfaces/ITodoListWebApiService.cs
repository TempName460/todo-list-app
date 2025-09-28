using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing to-do lists through a Web API,
/// including support for pagination.
/// </summary>
public interface ITodoListWebApiService
{
    /// <summary>
    /// Adds a new to-do list via the Web API.
    /// </summary>
    /// <param name="t">The to-do list model to add.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object representing the newly added to-do list.
    /// </returns>
    Task<TodoList> AddAsync(TodoList t);

    /// <summary>
    /// Retrieves all to-do lists with pagination support.
    /// </summary>
    /// <param name="pageNum">The page number to retrieve.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <returns>
    /// A <see cref="Paginated{T}"/> collection of <see cref="TodoList"/> objects.
    /// </returns>
    Task<Paginated<TodoList>> GetAllAsync(int pageNum, int pageSize);

    /// <summary>
    /// Retrieves a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object if found; otherwise, <c>null</c>.
    /// </returns>
    Task<TodoList?> GetByIdAsync(int id);

    /// <summary>
    /// Updates an existing to-do list via the Web API.
    /// </summary>
    /// <param name="t">The to-do list model containing updated values.</param>
    /// <returns>
    /// <c>true</c> if the update succeeded; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> UpdateAsync(TodoList t);

    /// <summary>
    /// Deletes a to-do list by its identifier via the Web API.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>
    /// <c>true</c> if the to-do list was deleted successfully; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> DeleteAsync(int id);
}
