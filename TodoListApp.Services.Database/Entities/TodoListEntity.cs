using System.Collections.ObjectModel;

namespace TodoListApp.Services.Database.Entities;

/// <summary>
/// TodoList Entity class for database.
/// </summary>
public class TodoListEntity
{
    /// <summary>
    /// Gets or sets TodoList Entity Primary Key - Id.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets TodoList Entity Title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets TodoList Entity Description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets TodoList Entity Start Date.
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Today;

    /// <summary>
    /// Gets or sets the navigation property to the related collection of Task entities.
    /// One-to-many relationship: a TodoList can have many Tasks.
    /// </summary>
    public ICollection<TaskEntity> Tasks { get; set; } = new Collection<TaskEntity>();
}
