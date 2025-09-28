using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for searching tasks using various filter criteria.
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// Searches tasks based on the provided filter criteria.
    /// </summary>
    /// <param name="title">
    /// Optional filter for the task title.
    /// Matches tasks that contain this value in their title.
    /// </param>
    /// <param name="createdFrom">
    /// Optional filter for the minimum task creation (start) date (inclusive).
    /// </param>
    /// <param name="createdTo">
    /// Optional filter for the maximum task creation (start) date (inclusive).
    /// </param>
    /// <param name="dueFrom">
    /// Optional filter for the minimum task due date (inclusive).
    /// </param>
    /// <param name="dueTo">
    /// Optional filter for the maximum task due date (inclusive).
    /// </param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects
    /// that match the given search criteria.
    /// </returns>
    Task<IEnumerable<TaskM>> SearchAsync(string? title, DateTime? createdFrom, DateTime? createdTo, DateTime? dueFrom, DateTime? dueTo);
}
