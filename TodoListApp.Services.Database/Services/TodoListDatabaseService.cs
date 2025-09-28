using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;

/// <summary>
/// Provides database operations for managing to-do lists.
/// Implements the <see cref="ITodoListService"/> interface.
/// </summary>
public class TodoListDatabaseService : ITodoListService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context used to access entities.</param>
    public TodoListDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Adds a new to-do list to the database.
    /// </summary>
    /// <param name="t">The to-do list model to add.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object representing the newly added to-do list.
    /// </returns>
    public async Task<TodoList> AddAsync(TodoList t)
    {
        var entity = TodoListMapper.ToEntity(t);
        _ = this.context.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

    /// <summary>
    /// Retrieves all to-do lists from the database.
    /// </summary>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TodoList"/> objects.
    /// </returns>
    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        return await this.context.TodoLists.Select(p => TodoListMapper.ToModel(p)).ToListAsync();
    }

    /// <summary>
    /// Retrieves a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>
    /// A <see cref="TodoList"/> object if found; otherwise, <c>null</c>.
    /// </returns>
    public async Task<TodoList?> GetByIdAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);

        if (entity == null)
        {
            return null;
        }

        return TodoListMapper.ToModel(entity);
    }

    /// <summary>
    /// Updates an existing to-do list in the database.
    /// </summary>
    /// <param name="t">The to-do list model with updated values.</param>
    /// <returns>
    /// <c>true</c> if the to-do list was updated successfully; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> UpdateAsync(TodoList t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var entity = await this.context.TodoLists.FindAsync(t.Id);

        if (entity == null)
        {
            return false;
        }

        entity.Title = t.Title;
        entity.Description = t.Description;
        entity.StartDate = t.StartDate;

        _ = await this.context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Deletes a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>
    /// <c>true</c> if the to-do list was deleted; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);

        if (entity == null)
        {
            return false;
        }

        _ = this.context.TodoLists.Remove(entity);
        _ = await this.context.SaveChangesAsync();

        return true;
    }
}
