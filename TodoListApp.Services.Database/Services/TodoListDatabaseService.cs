using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;
public class TodoListDatabaseService : ITodoListService
{
    private readonly TodoListDbContext context;

    public TodoListDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    // Create
    public async Task<TodoList> AddAsync(TodoList t)
    {
        var entity = TodoListMapper.ToEntity(t);
        _ = this.context.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

    // Read
    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        return await this.context.TodoLists.Select(p => TodoListMapper.ToModel(p)).ToListAsync();
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);

        if (entity == null)
        {
            return null;
        }

        return TodoListMapper.ToModel(entity);
    }

    // Update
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
        entity.OwnerId = t.OwnerId;

        _ = await this.context.SaveChangesAsync();
        return true;
    }

    // Delete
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
