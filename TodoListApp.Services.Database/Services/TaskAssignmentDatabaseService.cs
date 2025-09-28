using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;

/// <summary>
/// Provides database operations for managing task assignments to users.
/// Implements the <see cref="ITaskAssignmentService"/> interface.
/// </summary>
public class TaskAssignmentDatabaseService : ITaskAssignmentService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskAssignmentDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context used to access entities.</param>
    public TaskAssignmentDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Assigns a task to a user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to assign.</param>
    /// <param name="userId">The identifier of the user receiving the assignment.</param>
    /// <returns>
    /// A <see cref="TaskAssignment"/> model representing the new assignment.
    /// </returns>
    public async Task<TaskAssignment> AssignTaskAsync(int taskId, string userId)
    {
        var assignment = new TaskAssignment
        {
            TaskId = taskId,
            UserId = userId,
        };

        var entity = TodoListMapper.ToEntity(assignment);

        _ = this.context.TaskAssignments.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

    /// <summary>
    /// Retrieves all tasks assigned to a given user, with optional filtering and sorting.
    /// </summary>
    /// <param name="userId">The identifier of the user whose tasks should be retrieved.</param>
    /// <param name="isCompleted">Optional filter for task completion status.</param>
    /// <param name="sortBy">
    /// Optional sorting criteria: "TITLE", "DUEDATE", or null (default: by Id).
    /// </param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects assigned to the user.
    /// </returns>
    public async Task<IEnumerable<TaskM>> GetAllAsync(string userId, bool? isCompleted = null, string? sortBy = null)
    {
        var query = await this.context.TaskAssignments
            .Where(t => t.UserId == userId)
            .Select(t => t.Task)
            .ToListAsync();

        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value).ToList();
        }

        query = sortBy?.ToUpperInvariant() switch
        {
            "TITLE" => query.OrderBy(t => t.Title).ToList(),
            "DUEDATE" => query.OrderBy(t => t.EndDate).ToList(),
            _ => query.OrderBy(t => t.Id).ToList()
        };

        return query.Select(t => TodoListMapper.ToModel(t));
    }

    /// <summary>
    /// Removes an assignment of a task from a user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to unassign.</param>
    /// <param name="userId">The identifier of the user to unassign the task from.</param>
    /// <returns>
    /// <c>true</c> if the assignment was found and removed; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> RemoveAsync(int taskId, string userId)
    {
        var entity = await this.context.TaskAssignments.FirstOrDefaultAsync(t => t.TaskId == taskId && t.UserId == userId);

        if (entity == null)
        {
            return false;
        }

        _ = this.context.TaskAssignments.Remove(entity);
        _ = await this.context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Updates the completion status of a task assigned to a user.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="userId">The identifier of the user assigned to the task.</param>
    /// <param name="isCompleted">The new completion status of the task.</param>
    /// <returns>
    /// <c>true</c> if the task status was updated successfully; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> UpdateTaskStatusAsync(int taskId, string userId, bool isCompleted)
    {
        var entity = await this.context.TaskAssignments.Include(t => t.Task).FirstOrDefaultAsync(t => t.TaskId == taskId && t.UserId == userId);

        if (entity == null)
        {
            return false;
        }

        entity.Task.IsCompleted = isCompleted;
        _ = this.context.SaveChangesAsync();
        return true;
    }
}
