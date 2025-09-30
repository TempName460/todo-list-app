using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Models;

public class CommentModel
{
    /// <summary>
    /// Gets or sets the unique identifier for the comment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the text of the comment.
    /// </summary>
    [Required]
    [MinLength(5)]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date of the comment.
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the last updated date of the comment.
    /// </summary>
    public DateTime UpdatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets Task Entity Task Id.
    /// </summary>
    public int TaskId { get; set; }
}
