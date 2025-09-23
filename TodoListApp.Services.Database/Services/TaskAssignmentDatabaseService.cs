using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TodoListApp.Services.Database.Services;
public class TaskAssignmentDatabaseService : ITaskAssignmentService
{
    private readonly TodoListDbContext context;

    public TaskAssignmentDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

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

    public async Task<IEnumerable<TaskModel>> GetAllAsync(string userId, bool? isCompleted = null, string? sortBy = null)
    {
        var res = await this.context.TaskAssignments
            .Where(t => t.UserId == userId)
            .Select(t => t.Task)
            .ToListAsync();

        if (isCompleted.HasValue)
        {
            res = res.Where(t => t.IsCompleted == isCompleted.Value).ToList();
        }

        res = sortBy?.ToUpperInvariant() switch
        {
            "TITLE" => res.OrderBy(t => t.Title).ToList(),
            "DUEDATE" => res.OrderBy(t => t.EndDate).ToList(),
            _ => res.OrderBy(t => t.Id).ToList()
        };

        return res.Select(t => TodoListMapper.ToModel(t));
    }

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

    public async Task<bool> UpdateTaskStatusAsync(int taskId, string userId, bool IsCompleted)
    {
        var entity = await this.context.TaskAssignments.Include(t => t.Task).FirstOrDefaultAsync(t => t.TaskId == taskId && t.UserId == userId);

        if (entity == null)
        {
            return false;
        }

        entity.Task.IsCompleted = IsCompleted;
        _ = this.context.SaveChangesAsync();
        return true;
    }
}
