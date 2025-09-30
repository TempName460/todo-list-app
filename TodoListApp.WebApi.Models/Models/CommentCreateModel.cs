using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents the data required to create a new comment.
/// </summary>
public class CommentCreateModel
{
    /// <summary>
    /// Gets or sets the text of the comment.
    /// </summary>
    [Required]
    [MinLength(5)]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;
}
