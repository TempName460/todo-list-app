namespace TodoListApp.Services.Database.Entities;
public class TaskEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    //public int TaskStatusId { get; set; }

    public bool IsCompleted { get; set; }

    public int TodoListId { get; set; }

    public TodoListEntity? TodoList { get; set; }

    public IEnumerable<TaskAssignmentEntity> Assignments { get; set; } = new List<TaskAssignmentEntity>();
}
