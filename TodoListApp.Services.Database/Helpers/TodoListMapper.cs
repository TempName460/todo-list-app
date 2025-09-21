using TodoListApp.Services.Database.Entities;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Helper;
public static class TodoListMapper
{
    public static TodoList ToModel(TodoListEntity todoListEntity)
    {
        ArgumentNullException.ThrowIfNull(todoListEntity);

        return new TodoList
        {
            Id = todoListEntity.Id,
            Title = todoListEntity.Title,
            Description = todoListEntity.Description,
            StartDate = todoListEntity.StartDate,
            OwnerId = todoListEntity.OwnerId,
        };
    }

    public static TodoListEntity ToEntity(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListEntity
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            StartDate = todoList.StartDate,
            OwnerId = todoList.OwnerId,
        };
    }
}
