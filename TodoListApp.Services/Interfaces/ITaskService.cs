using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;
public interface ITaskService
{
    // CRUD - Create, Read, Update, Delete
    // Create
    Task<TaskM> AddAsync(int todoListId, TaskM t);

    // Read
    Task<IEnumerable<TaskM>> GetAllAsync(int todoListId);

    Task<TaskM?> GetByIdAsync(int todoListId, int id);

    // Update
    Task<bool> UpdateAsync(int todoListId, TaskM t);

    // Delete
    Task<bool> DeleteAsync(int todoListId, int id);
}
