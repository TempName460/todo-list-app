using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Entities;
using TodoListApp.Services.Database.Helpers;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Services;

/// <summary>
/// Provides database operations for managing tags and their relationships with tasks.
/// Implements the <see cref="ITagService"/> interface.
/// </summary>
public class TagDatabaseService : ITagService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TagDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context used to access entities.</param>
    public TagDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Adds a tag to a task. If the tag does not exist, it will be created.
    /// </summary>
    /// <param name="taskId">The identifier of the task to assign the tag to.</param>
    /// <param name="tagName">The name of the tag to add.</param>
    /// <returns>
    /// A <see cref="Tag"/> object representing the tag that was added or created.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown if the task does not exist.</exception>
    public async Task<Tag> AddAsync(int taskId, string tagName)
    {
        var task = await this.context.Tasks.Include(t => t.TaskTags).ThenInclude(tt => tt.Tasks).FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null)
        {
            throw new ArgumentException($"Task {taskId} not found.");
        }

        var tag = await this.context.Tags.FirstOrDefaultAsync(t => t.Name == tagName);

        if (tag == null)
        {
            tag = new TagEntity { Name = tagName };
            _ = this.context.Tags.Add(tag);
            _ = await this.context.SaveChangesAsync();
        }

        if (!task!.TaskTags.Any(t => t.TagId == tag.Id))
        {
            task.TaskTags.Add(TodoListMapper.CreateTaskTagEntity(task.Id, tag.Id));
            _ = await this.context.SaveChangesAsync();
        }

        return new Tag { Id = tag.Id, Name = tagName };
    }

    /// <summary>
    /// Removes a tag assignment from a task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="tagId">The identifier of the tag.</param>
    /// <returns>
    /// <c>true</c> if the tag was successfully removed; otherwise, <c>false</c>.
    /// </returns>
    public async Task<bool> DeleteAsync(int taskId, int tagId)
    {
        var task = await this.context.Tasks.Include(t => t.TaskTags).ThenInclude(tt => tt.Tasks).FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null)
        {
            return false;
        }

        var tag = task.TaskTags.FirstOrDefault(t => t.TagId == tagId);

        if (tag == null)
        {
            return false;
        }

        _ = task.TaskTags.Remove(tag);
        _ = await this.context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Retrieves all tags from the database, ordered by name.
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="Tag"/> objects.</returns>
    public async Task<IEnumerable<Tag>> GetAllTagsAsync()
    {
        return await this.context.Tags
                .OrderBy(t => t.Name)
                .Select(t => TodoListMapper.ToModel(t))
                .ToListAsync();
    }

    /// <summary>
    /// Retrieves all tags associated with a given task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="Tag"/> objects for the given task,
    /// or an empty collection if no tags exist.
    /// </returns>
    public async Task<IEnumerable<Tag>> GetTagsForTaskAsync(int taskId)
    {
        var task = await this.context.Tasks.Include(t => t.TaskTags).ThenInclude(tt => tt.Tags).FirstOrDefaultAsync(t => t.Id == taskId);

        return task?.TaskTags.Select(t => TodoListMapper.ToModel(t.Tags))
               ?? Enumerable.Empty<Tag>();
    }

    /// <summary>
    /// Retrieves all tasks associated with a given tag.
    /// </summary>
    /// <param name="tagId">The identifier of the tag.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects associated with the tag,
    /// or an empty collection if no tasks are found.
    /// </returns>
    public async Task<IEnumerable<TaskM>> GetTaskFromTagAsync(int tagId)
    {
        var tag = await this.context.Tags.Include(t => t.TaskTags).ThenInclude(tt => tt.Tasks).FirstOrDefaultAsync(t => t.Id == tagId);

        return tag?.TaskTags.Select(t => TodoListMapper.ToModel(t.Tasks)) ?? Enumerable.Empty<TaskM>();
    }
}
