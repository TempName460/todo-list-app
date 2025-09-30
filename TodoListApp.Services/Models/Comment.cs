namespace TodoListApp.Services.Models;

/// <summary>
/// Represents a comment that belongs to a specific task.
/// </summary>
public class Comment
{
    /// <summary>
    /// Gets or sets the unique identifier of the comment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the text of the comment.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the creation date of the comment.
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the last updated date of the comment.
    /// </summary>
    public DateTime UpdatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the task id of the comment.
    /// </summary>
    public int TaskId { get; set; }
}
