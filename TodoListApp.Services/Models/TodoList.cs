namespace TodoListApp.Services.Models;

/// <summary>
/// Represents a to-do list that contains multiple tasks.
/// </summary>
public class TodoList
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description of the to-do list.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the to-do list was created or started.
    /// </summary>
    public DateTime StartDate { get; set; }
}
