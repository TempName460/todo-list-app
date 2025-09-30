using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;
public interface ISearchWebApiService
{
    Task<Paginated<TaskM>> SearchAsync(string? title, DateTime? createdFrom, DateTime? createdTo, DateTime? dueFrom, DateTime? dueTo, int pageNum, int pageSize);
}
