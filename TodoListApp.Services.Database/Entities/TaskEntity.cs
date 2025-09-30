namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// Task entity for database.
/// </summary>
public class TaskEntity
{
    /// <summary>
    /// Gets or sets Task Entity Primary Key - Id.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets Task Entity Title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets Task Entity Description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets Task Entity Start Date.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Gets or sets Task Entity Due Date.
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether Task Entity is Completed
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets Task Entity TodoList Id.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the related TodoList entity.
    /// One-to-many relationship: a TodoList can have many Tasks.
    /// </summary>
    public TodoListEntity? TodoList { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the related TaskAssignment entity.
    /// Many-to-many relationship: a Task can have many TasksAssignments.
    /// </summary>
    public IEnumerable<TaskAssignmentEntity> Assignments { get; set; } = new List<TaskAssignmentEntity>();

    /// <summary>
    /// Gets or sets the collection of task-tag relationships that link this tag to tasks.
    /// </summary>
    public ICollection<TaskTagEntity> TaskTags { get; set; } = new List<TaskTagEntity>();

    /// <summary>
    /// Gets or sets the navigation property to the related Comment entity.
    /// Many-to-many relationship: a Task can have many Comments.
    /// </summary>
    public ICollection<CommentEntity> Comments { get; set; } = new List<CommentEntity>();
}
