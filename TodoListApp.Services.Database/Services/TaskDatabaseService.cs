using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;
public class TaskDatabaseService : ITaskService
{
    private readonly TodoListDbContext context;

    public TaskDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    public async Task<TaskM> AddAsync(int todoListId, TaskM t)
    {
        var entity = TodoListMapper.ToEntity(t);
        entity.TodoListId = todoListId;

        _ = this.context.Tasks.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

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

    public async Task<IEnumerable<TaskM>> GetAllAsync(int todoListId)
    {
        return await this.context.Tasks.Where(t => t.TodoListId == todoListId).Select(t => TodoListMapper.ToModel(t)).ToListAsync();
    }

    public async Task<TaskM?> GetByIdAsync(int todoListId, int id)
    {
        var entity = await this.context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoListId == todoListId);

        if (entity == null)
        {
            return null;
        }

        return TodoListMapper.ToModel(entity);
    }

    public async Task<bool> UpdateAsync(int todoListId, TaskM t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var entity = await this.context.Tasks.FirstOrDefaultAsync(task => task.Id == t.Id && task.TodoListId == t.TodoListId);

        if (entity == null)
        {
            return false;
        }

        entity.TodoListId = todoListId;

        TodoListMapper.ApplyChanges(entity, t);

        _ = await this.context.SaveChangesAsync();
        return true;
    }
}
