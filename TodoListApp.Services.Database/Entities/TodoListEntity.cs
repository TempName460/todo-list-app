using System.Collections.ObjectModel;

namespace TodoListApp.Services.Database.Entities;

public class TodoListEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Today;

    public string OwnerId { get; set; } = string.Empty;

    public ICollection<TaskEntity> Tasks { get; set; } = new Collection<TaskEntity>();
}
