namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// Represents the many-to-many relationship between tasks and tags.
/// A task can have multiple tags, and a tag can be assigned to multiple tasks.
/// </summary>
public class TaskTagEntity
{
    /// <summary>
    /// Gets or sets the foreign key identifier for the associated task.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property for the related task.
    /// </summary>
    public TaskEntity? Tasks { get; set; }

    /// <summary>
    /// Gets or sets the foreign key identifier for the associated tag.
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property for the related tag.
    /// </summary>
    public TagEntity? Tags { get; set; }
}
