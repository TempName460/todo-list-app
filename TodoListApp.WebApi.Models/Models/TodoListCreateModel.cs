using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents the data required to create a new to-do list.
/// </summary>
public class TodoListCreateModel
{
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
}
