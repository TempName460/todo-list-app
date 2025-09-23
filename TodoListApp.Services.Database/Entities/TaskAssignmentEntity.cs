namespace TodoListApp.Services.Database.Entities;
public class TaskAssignmentEntity
{
    public int Id { get; set; }

    public int TaskId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public TaskEntity Task { get; set; } = null!;
}
