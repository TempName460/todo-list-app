namespace TodoListApp.WebApp.Models;

public class PaginatedSearchTaskViewModel : PaginatedTaskViewModel
{
    public string? Title { get; set; }

    public DateTime? CreatedFrom { get; set; }

    public DateTime? CreatedTo { get; set; }

    public DateTime? DueFrom { get; set; }

    public DateTime? DueTo { get; set; }
    public int PageNum { get; internal set; }
    public int PageSize { get; internal set; }
}
