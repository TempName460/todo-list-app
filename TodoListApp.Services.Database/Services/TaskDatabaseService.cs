using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;

/// <summary>
/// Provides database operations for managing tasks within a to-do list.
/// Implements the <see cref="ITaskService"/> interface.
/// </summary>
public class TaskDatabaseService : ITaskService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context used to access entities.</param>
    public TaskDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Adds a new task to the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list the task belongs to.</param>
    /// <param name="t">The task model to add.</param>
    /// <returns>
    /// A <see cref="TaskM"/> object representing the newly added task.
    /// </returns>
    public async Task<TaskM> AddAsync(int todoListId, TaskM t)
    {
        var entity = TodoListMapper.ToEntity(t);
        entity.TodoListId = todoListId;

        _ = this.context.Tasks.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

    /// <summary>
    /// Deletes a task from the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list the task belongs to.</param>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>
    /// <c>true</c> if the task was deleted; otherwise, <c>false</c> if the task was not found.
    /// </returns>
    public async Task<bool> DeleteAsync(int todoListId, int id)
    {
        var entity = await this.context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoListId == todoListId);

        if (entity == null)
        {
            return false;
        }

        _ = this.context.Tasks.Remove(entity);
        _ = await this.context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Retrieves all tasks for the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects belonging to the to-do list.
    /// </returns>
    public async Task<IEnumerable<TaskM>> GetAllAsync(int todoListId)
    {
        return await this.context.Tasks.Where(t => t.TodoListId == todoListId).Select(t => TodoListMapper.ToModel(t)).ToListAsync();
    }

    /// <summary>
    /// Retrieves a task by its identifier within the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task.</param>
    /// <returns>
    /// A <see cref="TaskM"/> object if found; otherwise, <c>null</c>.
    /// </returns>
    public async Task<TaskM?> GetByIdAsync(int todoListId, int id)
    {
        var entity = await this.context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoListId == todoListId);

        if (entity == null)
        {
            return null;
        }

        return TodoListMapper.ToModel(entity);
    }

    /// <summary>
    /// Updates an existing task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list the task belongs to.</param>
    /// <param name="t">The task model with updated values.</param>
    /// <returns>
    /// <c>true</c> if the task was updated successfully; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> UpdateAsync(int todoListId, TaskM t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var entity = await this.context.Tasks.FirstOrDefaultAsync(task => task.Id == t.Id && task.TodoListId == t.TodoListId);

        if (entity == null)
        {
            return false;
        }

        TodoListMapper.ApplyChanges(entity, t);

        entity.TodoListId = todoListId;

        _ = await this.context.SaveChangesAsync();
        return true;
    }
}
