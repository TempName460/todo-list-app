using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Helpers;

public static class TodoListMapper
{
    public static TodoList ToDTOModelFromViewModel(TodoListViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoList()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
        };
    }

    public static TaskM ToDTOModelFromViewModel(TaskViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskM()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    public static TodoListViewModel ToViewModelFromToDTOModel(TodoList model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoListViewModel()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
        };
    }

    public static TaskViewModel ToViewModelFromToDTOModel(TaskM model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskViewModel()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }
}
