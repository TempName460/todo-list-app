using System.Globalization;
using TodoListApp.Services.Models;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Helpers;

/// <summary>
/// Provides mapping utilities between WebApp ViewModels and Service-layer DTO models.
/// </summary>
public static class TodoListMapper
{
    /// <summary>
    /// Converts a <see cref="TodoListViewModel"/> into a <see cref="TodoList"/> DTO model.
    /// </summary>
    /// <param name="model">The view model representing the to-do list.</param>
    /// <returns>A <see cref="TodoList"/> DTO model.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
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

    /// <summary>
    /// Converts a <see cref="TaskViewModel"/> into a <see cref="TaskM"/> DTO model.
    /// </summary>
    /// <param name="model">The view model representing a task.</param>
    /// <returns>A <see cref="TaskM"/> DTO model.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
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

    /// <summary>
    /// Converts a <see cref="TodoList"/> DTO model into a <see cref="TodoListViewModel"/>.
    /// </summary>
    /// <param name="model">The DTO model representing the to-do list.</param>
    /// <returns>A <see cref="TodoListViewModel"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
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

    /// <summary>
    /// Converts a <see cref="TaskM"/> DTO model into a <see cref="TaskViewModel"/>.
    /// </summary>
    /// <param name="model">The DTO model representing the task.</param>
    /// <returns>A <see cref="TaskViewModel"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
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

    // ----------------------------- To Paginated View Model from Paginated -----------------------------------------------

    /// <summary>
    /// Maps a paginated list of <see cref="TodoList"/> DTOs into a <see cref="PaginatedTodoListViewModel"/>.
    /// </summary>
    /// <param name="lists">The paginated list of DTO models.</param>
    /// <returns>A <see cref="PaginatedTodoListViewModel"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lists"/> is null.</exception>
    public static PaginatedTodoListViewModel ToPaginatedTodoListViewModel(Paginated<TodoList> lists)
    {
        ArgumentNullException.ThrowIfNull(lists);

        return new PaginatedTodoListViewModel()
        {
            Items = lists.Items.Select(m => ToViewModelFromToDTOModel(m)),
            TotalItems = lists.TotalItems,
            ItemsPerPage = lists.ItemsPerPage,
            CurrentPage = lists.CurrentPage,
        };
    }

    /// <summary>
    /// Maps a paginated list of <see cref="TaskM"/> DTOs into a <see cref="PaginatedTaskViewModel"/>.
    /// </summary>
    /// <param name="lists">The paginated list of DTO models.</param>
    /// <returns>A <see cref="PaginatedTaskViewModel"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lists"/> is null.</exception>
    public static PaginatedTaskViewModel ToPaginatedTaskViewModel(Paginated<TaskM> lists)
    {
        ArgumentNullException.ThrowIfNull(lists);

        return new PaginatedTaskViewModel()
        {
            Items = lists.Items.Select(m => ToViewModelFromToDTOModel(m)),
            TotalItems = lists.TotalItems,
            ItemsPerPage = lists.ItemsPerPage,
            CurrentPage = lists.CurrentPage,
            TodoListId = lists.Items.Any() ? lists.Items.First().TodoListId : 0,
        };
    }

    /// <summary>
    /// Maps a paginated list of <see cref="TaskM"/> DTOs into a <see cref="PaginatedAssignedTaskViewModel"/>.
    /// </summary>
    /// <param name="lists">The paginated list of DTO models.</param>
    /// <param name="userId">The user ID associated with the assigned tasks.</param>
    /// <param name="isCompleted">Optional filter for task completion status.</param>
    /// <param name="sortBy">Optional sorting parameter (e.g., title or due date).</param>
    /// <param name="pageNum">The current page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <returns>A <see cref="PaginatedAssignedTaskViewModel"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lists"/> is null.</exception>
    public static PaginatedAssignedTaskViewModel ToPaginatedAssignedTaskViewModel(Paginated<TaskM> lists, string userId, bool? isCompleted = null, string? sortBy = null, int pageNum = 1, int pageSize = 5)
    {
        ArgumentNullException.ThrowIfNull(lists);

        return new PaginatedAssignedTaskViewModel()
        {
            Items = lists.Items.Select(m => ToViewModelFromToDTOModel(m)),
            TotalItems = lists.TotalItems,
            ItemsPerPage = lists.ItemsPerPage,
            CurrentPage = lists.CurrentPage,
            TodoListId = lists.Items.First().TodoListId,
            UserId = userId,
            IsCompleted = isCompleted,
            SortBy = sortBy,
            PageNum = pageNum,
            PageSize = pageSize,
        };
    }

    public static PaginatedSearchTaskViewModel ToPaginatedSearchTaskViewModel(Paginated<TaskM> lists, string? title, DateTime? createdFrom, DateTime? createdTo, DateTime? dueFrom, DateTime? dueTo, int pageNum = 1, int pageSize = 5)
    {
        ArgumentNullException.ThrowIfNull(lists);

        return new PaginatedSearchTaskViewModel()
        {
            Items = lists.Items.Select(m => ToViewModelFromToDTOModel(m)),
            TotalItems = lists.TotalItems,
            ItemsPerPage = lists.ItemsPerPage,
            CurrentPage = lists.CurrentPage,
            TodoListId = lists.Items.First().TodoListId,
            Title = title,
            CreatedFrom = createdFrom,
            CreatedTo = createdTo,
            DueFrom = dueFrom,
            DueTo = dueTo,
            PageNum = pageNum,
            PageSize = pageSize,
        };
    }
}
