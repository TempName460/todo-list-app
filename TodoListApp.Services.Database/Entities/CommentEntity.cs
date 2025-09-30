namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// Represents a comment that can be assigned to one tasks
/// </summary>
public class CommentEntity
{
    /// <summary>
    /// Gets or sets the unique identifier for the comment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the text of the comment.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date of the comment.
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the last updated date of the comment.
    /// </summary>
    public DateTime UpdatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets Task Entity Task Id.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the Task Entity.
    /// </summary>
    public TaskEntity Task { get; set; } = null!;
}
