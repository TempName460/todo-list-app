using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

public class TaskViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    //public int TaskStatusId { get; set; }

    public bool IsCompleted { get; set; }

    [Required]
    public int TodoListId { get; set; }

    public bool IsLate => !this.IsCompleted && DateTime.Now > this.EndDate;
}
