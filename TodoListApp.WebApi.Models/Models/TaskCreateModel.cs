using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents the data required to create a new task within a to-do list.
/// </summary>
public class TaskCreateModel
{
    /// <summary>
    /// Gets or sets the title of the task.
    /// Must be between 5 and 50 characters in length.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description of the task.
    /// Maximum length is 150 characters.
    /// </summary>
    [MaxLength(150)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date when the task was created or started.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Gets or sets the due date of the task.
    /// This field is required.
    /// </summary>
    [Required]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task has been completed.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list that this task belongs to.
    /// This field is required.
    /// </summary>
    [Required]
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task is considered late.
    /// A task is late if not completed by the <see cref="EndDate"/>.
    /// </summary>
    public bool IsLate { get; set; }
}
