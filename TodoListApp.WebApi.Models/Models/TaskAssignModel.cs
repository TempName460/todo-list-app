namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents the data required to assign a task to a specific user.
/// </summary>
public class TaskAssignModel
{
    /// <summary>
    /// Gets or sets the identifier of the user to whom the task will be assigned.
    /// </summary>
    public string? UserId { get; set; }
}
