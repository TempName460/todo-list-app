using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

public interface ITodoListService
{
    // CRUD - Create, Read, Update, Delete
    // Create
    Task<TodoList> AddAsync(TodoList t);

    // Read
    Task<IEnumerable<TodoList>> GetAllAsync();

    Task<TodoList?> GetByIdAsync(int id);

    // Update
    Task<bool> UpdateAsync(TodoList t);

    // Delete
    Task<bool> DeleteAsync(int id);
}
