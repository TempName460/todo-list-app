using TodoListApp.Services.Models;

namespace TodoListApp.Services.Tests.Helpers;
public static class Utils
{
    public static TodoList CreateCorrectTodoListModel(int id)
    {
        return new TodoList() { Id = id, Title = $"{id}", Description = $"{id}", StartDate = DateTime.Today, OwnerId = Guid.NewGuid().ToString() };
    }
}
