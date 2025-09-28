namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// Represents a tag entity in the database.
/// Tags are used to categorize or label tasks.
/// </summary>
public class TagEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the tag.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the collection of task-tag relationships that link this tag to tasks.
    /// </summary>
    public ICollection<TaskTagEntity> TaskTags { get; set; } = new List<TaskTagEntity>();
}
