using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Helpers;

public static class TodoListMapperApi
{
    // ToApiModelFromCreateModel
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

    public static Services.Models.TaskModel ToApiModelFromCreateModel(TaskCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Services.Models.TaskModel
        {
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            //TaskStatusId = model.TaskStatusId,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    // ToApiModelFromModel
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

    public static Services.Models.TaskModel ToApiModelFromModel(Models.TaskModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Services.Models.TaskModel
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            //TaskStatusId = model.TaskStatusId,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    // ToModelFromApiModel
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

    public static Models.TaskModel ToModelFromApiModel(Services.Models.TaskModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Models.TaskModel
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            //TaskStatusId = model.TaskStatusId,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }
}
