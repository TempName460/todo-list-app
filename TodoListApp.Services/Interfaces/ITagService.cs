using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing tags and their relationships with tasks.
/// </summary>
public interface ITagService
{
    /// <summary>
    /// Adds a tag to a specified task.
    /// If the tag does not exist, it will be created.
    /// </summary>
    /// <param name="taskId">The identifier of the task to assign the tag to.</param>
    /// <param name="tagName">The name of the tag to add.</param>
    /// <returns>
    /// A <see cref="Tag"/> object representing the tag that was added or created.
    /// </returns>
    Task<Tag> AddAsync(int taskId, string tagName);

    /// <summary>
    /// Retrieves all tags in the system, ordered by name.
    /// </summary>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="Tag"/> objects.
    /// </returns>
    Task<IEnumerable<Tag>> GetAllTagsAsync();

    /// <summary>
    /// Retrieves all tags associated with a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="Tag"/> objects linked to the task.
    /// </returns>
    Task<IEnumerable<Tag>> GetTagsForTaskAsync(int taskId);

    /// <summary>
    /// Retrieves all tasks associated with a specific tag.
    /// </summary>
    /// <param name="tagId">The identifier of the tag.</param>
    /// <returns>
    /// An <see cref="IEnumerable{T}"/> of <see cref="TaskM"/> objects linked to the tag.
    /// </returns>
    Task<IEnumerable<TaskM>> GetTaskFromTagAsync(int tagId);

    /// <summary>
    /// Removes a tag assignment from a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="tagId">The identifier of the tag to remove.</param>
    /// <returns>
    /// <c>true</c> if the tag assignment was removed successfully; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> DeleteAsync(int taskId, int tagId);
}
