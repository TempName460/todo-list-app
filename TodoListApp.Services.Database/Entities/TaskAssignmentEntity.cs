namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// TaskAssignment Entity for database.
/// </summary>
public class TaskAssignmentEntity
{
    /// <summary>
    /// Gets or sets Task Entity Primary Key - Id.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets Task Entity Foreign Key - TaskId.
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Gets or sets Task Entity Foreign Key - UserId.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the navigation property to the related Task entity.
    /// One-to-many relationship: a Task can have many Tasks.
    /// </summary>
    public TaskEntity Task { get; set; } = null!;
}
