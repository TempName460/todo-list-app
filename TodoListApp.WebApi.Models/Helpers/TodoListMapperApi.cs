using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Models.Helpers;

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
        };
    }

    public static Services.Models.TaskM ToApiModelFromCreateModel(TaskCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Services.Models.TaskM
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
        };
    }

    public static TaskM ToApiModelFromModel(TaskModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskM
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
        };
    }

    public static TaskModel ToModelFromApiModel(TaskM model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskModel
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
