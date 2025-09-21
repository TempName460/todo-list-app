using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

public class TodoListCreateModel
{
    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    [MinLength(5)]
    public string? Description { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;
}
