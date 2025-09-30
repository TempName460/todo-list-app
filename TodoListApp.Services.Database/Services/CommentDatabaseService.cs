using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;
public class CommentDatabaseService : ICommentService
{
    private readonly TodoListDbContext context;

    public CommentDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    public async Task<Comment> AddAsync(int taskId, Comment model)
    {
        var entity = TodoListMapper.ToEntity(model);
        entity.TaskId = taskId;

        _ = await this.context.AddAsync(entity);
        _ = await this.context.SaveChangesAsync();

        return TodoListMapper.ToModel(entity);
    }

    public async Task<bool> DeleteAsync(int commentId)
    {
        var entity = await this.context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);

        if (entity == null)
        {
            return false;
        }

        _ = this.context.Comments.Remove(entity);
        _ = this.context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Comment>> GetAllAsync(int taskId)
    {
        return await this.context.Comments.Where(c => c.TaskId == taskId).Select(c => TodoListMapper.ToModel(c)).ToListAsync();
    }

    public async Task<bool> UpdateAsync(int commentId, Comment model)
    {
        var entity = await this.context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);

        if (entity == null)
        {
            return false;
        }

        TodoListMapper.ApplyChanges(entity, model);
        _ = await this.context.SaveChangesAsync();

        return true;
    }
}
