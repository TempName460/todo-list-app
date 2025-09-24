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
}
