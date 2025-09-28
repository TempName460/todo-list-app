namespace TodoListApp.Services.Models;

/// <summary>
/// Represents the assignment of a task to a specific user.
/// </summary>
public class TaskAssignment
{
    /// <summary>
    /// Gets or sets the unique identifier of the task assignment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the task being assigned.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user to whom the task is assigned.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
}
