using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents a to-do list returned by the API.
/// </summary>
public class TodoListModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// Must be between 5 and 50 characters in length.
    /// </summary>
    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description of the to-do list.
    /// Maximum length is 200 characters.
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the date when the to-do list was created.
    /// </summary>
    public DateTime StartDate { get; set; }
}
