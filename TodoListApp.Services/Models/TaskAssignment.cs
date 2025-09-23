namespace TodoListApp.Services.Models;
public class TaskAssignment
{
    public int Id { get; set; }

    public int TaskId { get; set; }

    public string UserId { get; set; } = string.Empty;
}
