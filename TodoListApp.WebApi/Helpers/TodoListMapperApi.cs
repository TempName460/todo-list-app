using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Helpers;

public static class TodoListMapperApi
{
    public static TodoList ToApiModelFromCreateModel(TodoListCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoList
        {
            Title = model.Title,
            Description = model.Description,
            OwnerId = model.OwnerId,
        };
    }

    public static TodoList ToApiModelFromModel(TodoListModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoList
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            OwnerId = model.OwnerId,
        };
    }

    public static TodoListModel ToModelFromApiModel(TodoList model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoListModel
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            OwnerId = model.OwnerId,
        };
    }
}
