using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;

/// <summary>
/// Provides search functionality for tasks in the database.
/// Implements the <see cref="ISearchService"/> interface.
/// </summary>
public class SearchDatabaseService : ISearchService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context used to query tasks.</param>
    public SearchDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Searches tasks in the database using the specified filter criteria.
    /// </summary>
    /// <param name="title">Optional filter for task title (partial match).</param>
    /// <param name="createdFrom">Optional filter for the minimum start date (inclusive).</param>
    /// <param name="createdTo">Optional filter for the maximum start date (inclusive).</param>
    /// <param name="dueFrom">Optional filter for the minimum due date (inclusive).</param>
    /// <param name="dueTo">Optional filter for the maximum due date (inclusive).</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects
    /// that match the given search criteria.
    /// </returns>
    public async Task<IEnumerable<TaskM>> SearchAsync(string? title, DateTime? createdFrom, DateTime? createdTo, DateTime? dueFrom, DateTime? dueTo)
    {
        var query = this.context.Tasks.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(t => t.Title.Contains(title));
        }

        if (createdFrom.HasValue)
        {
            query = query.Where(t => t.StartDate >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            query = query.Where(t => t.StartDate <= createdTo.Value);
        }

        if (dueFrom.HasValue)
        {
            query = query.Where(t => t.EndDate >= dueFrom.Value);
        }
        if (dueTo.HasValue)
        {
            query = query.Where(t => t.EndDate <= dueTo.Value);
        }

        var result = await query.ToListAsync();

        return result.Select(t => TodoListMapper.ToModel(t));
    }
}
