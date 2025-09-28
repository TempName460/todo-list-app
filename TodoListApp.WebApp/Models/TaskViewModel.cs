using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a task item within a to-do list for the WebApp layer.
/// Includes metadata for validation and convenience properties such as lateness.
/// </summary>
public class TaskViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the task.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the task.
    /// This field is required and must be between 5 and 50 characters.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional description of the task (maximum 150 characters).
    /// </summary>
    [MaxLength(150)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the task starts.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Gets or sets the due date for completing the task.
    /// This field is required.
    /// </summary>
    [Required]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task is completed.
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the to-do list to which this task belongs.
    /// This field is required.
    /// </summary>
    [Required]
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets a value indicating whether the task is late.
    /// A task is considered late if it is not completed and the current date is past its <see cref="EndDate"/>.
    /// </summary>
    public bool IsLate => !this.IsCompleted && DateTime.Now > this.EndDate;
}
