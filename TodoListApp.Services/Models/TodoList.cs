namespace TodoListApp.Services.Models
{
    public class TodoList
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public string OwnerId { get; set; } = string.Empty;
    }
}
