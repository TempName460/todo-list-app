using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;
public interface ITaskService
{
    // CRUD - Create, Read, Update, Delete
    // Create
    Task<TaskModel> AddAsync(TaskModel t);

    // Read
    Task<IEnumerable<TaskModel>> GetAllAsync(int todoListId);

    Task<TaskModel?> GetByIdAsync(int todoListId, int id);

    // Update
    Task<bool> UpdateAsync(TaskModel t);

    // Delete
    Task<bool> DeleteAsync(int todoListId, int id);
}
