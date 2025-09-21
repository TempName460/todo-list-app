using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models;

public class TodoListModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    [MinLength(5)]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;
}
