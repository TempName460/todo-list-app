using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;
public interface ITaskAssignmentService
{
    // CRUD - Create, Read, Update, Delete
    // Create
    Task<TaskAssignment> AssignTaskAsync(int taskId, string userId);

    // Read
    Task<IEnumerable<TaskModel>> GetAllAsync(string userId, bool? isCompleted = null, string? sortBy = null);

    // Update
    Task<bool> UpdateTaskStatusAsync(int taskId, string userId, bool IsCompleted);

    // Delete
    Task<bool> RemoveAsync(int taskId, string userId);
}
