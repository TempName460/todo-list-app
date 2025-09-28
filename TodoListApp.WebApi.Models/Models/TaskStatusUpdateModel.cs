namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents the request model used to update
/// the completion status of a task.
/// </summary>
public class TaskStatusUpdateModel
{
    /// <summary>
    /// Gets or sets a value indicating whether the task is completed.
    /// </summary>
    public bool IsComplete { get; set; }
}
