using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a to-do list for the WebApp layer.
/// Contains metadata for validation and basic information such as title, description, and start date.
/// </summary>
public class TodoListViewModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// This field is required and must be between 5 and 50 characters.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description for the to-do list.
    /// Maximum length is 200 characters.
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date when the to-do list was created or started.
    /// </summary>
    public DateTime StartDate { get; set; }
}
