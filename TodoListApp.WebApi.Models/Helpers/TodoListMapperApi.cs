using Microsoft.AspNetCore.Mvc.ModelBinding;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Models.Helpers;

/// <summary>
/// Provides mapping methods between API models (DTOs) and domain/service models.
/// Used to translate data between API requests/responses and internal services.
/// </summary>
public static class TodoListMapperApi
{
    // ------------------------ ToApiModelFromCreateModel --------------------------------------------------------------

    /// <summary>
    /// Maps a <see cref="TodoListCreateModel"/> to a domain <see cref="TodoList"/>.
    /// </summary>
    /// <param name="model">The creation model received from the API request.</param>
    /// <returns>A domain model representing the to-do list.</returns>
    public static TodoList ToApiModelFromCreateModel(TodoListCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TodoList
        {
            Title = model.Title,
            Description = model.Description,
        };
    }

    /// <summary>
    /// Maps a <see cref="TaskCreateModel"/> to a domain <see cref="TaskM"/>.
    /// </summary>
    /// <param name="model">The creation model received from the API request.</param>
    /// <returns>A domain model representing the task.</returns>
    public static TaskM ToApiModelFromCreateModel(TaskCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskM
        {
            Title = model.Title,
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    /// <summary>
    /// Maps a <see cref="CommentCreateModel"/> to a domain <see cref="Comment"/>.
    /// </summary>
    /// <param name="model">The creation model received from the API request.</param>
    /// <returns>A domain model representing the task.</returns>
    public static Comment ToApiModelFromCreateModel(CommentCreateModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Comment
        {
            Description = model.Description,
        };
    }

    // ------------------------------- ToApiModelFromModel -----------------------------------------------------------

    /// <summary>
    /// Maps a <see cref="TodoListModel"/> (API DTO) to a domain <see cref="TodoList"/>.
    /// </summary>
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

    /// <summary>
    /// Maps a <see cref="TaskModel"/> (API DTO) to a domain <see cref="TaskM"/>.
    /// </summary>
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
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    /// <summary>
    /// Maps a <see cref="TagModel"/> (API DTO) to a domain <see cref="Tag"/>.
    /// </summary>
    public static Tag ToApiModelFromModel(TagModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Tag
        {
            Id = model.Id,
            Name = model.Name,
        };
    }


    /// <summary>
    /// Maps a <see cref="CommentModel"/> (API DTO) to a domain <see cref="Comment"/>.
    /// </summary>
    public static Comment ToApiModelFromModel(CommentModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new Comment
        {
            Id = model.Id,
            Description = model.Description,
            StartDate = model.StartDate,
            UpdatedDate = model.UpdatedDate,
            TaskId = model.TaskId,
        };
    }

    // ---------------------------------- ToModelFromApiModel ------------------------------------------------------

    /// <summary>
    /// Maps a domain <see cref="TodoList"/> to an API <see cref="TodoListModel"/>.
    /// </summary>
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

    /// <summary>
    /// Maps a domain <see cref="TaskM"/> to an API <see cref="TaskModel"/>.
    /// </summary>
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
            IsCompleted = model.IsCompleted,
            TodoListId = model.TodoListId,
        };
    }

    /// <summary>
    /// Maps a domain <see cref="Tag"/> to an API <see cref="TagModel"/>.
    /// </summa
    public static TagModel ToModelFromApiModel(Tag model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TagModel
        {
            Id = model.Id,
            Name = model.Name,
        };
    }

    /// <summary>
    /// Maps a domain <see cref="Comment"/> to an API <see cref="CommentModel"/>.
    /// </summa
    public static CommentModel ToModelFromApiModel(Comment model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new CommentModel
        {
            Id = model.Id,
            Description = model.Description,
            StartDate = model.StartDate,
            UpdatedDate = model.UpdatedDate,
            TaskId = model.TaskId,
        };
    }

    // -------------------------------- Paginated Response ---------------------------------------------------------------------

    /// <summary>
    /// Creates a paginated response model for API responses.
    /// </summary>
    /// <typeparam name="T">The type of the items being paginated.</typeparam>
    /// <param name="models">The items to include in the current page.</param>
    /// <param name="totalCount">The total number of items.</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="pageNum">The current page number.</param>
    /// <returns>A <see cref="PaginatedModel{T}"/> representing the paginated result.</returns>
    public static PaginatedModel<T> CreatePaginatedReponse<T>(List<T> models, int totalCount, int pageSize, int pageNum)
    {
        return new PaginatedModel<T>
        {
            Items = models,
            TotalItems = totalCount,
            ItemsPerPage = pageSize,
            CurrentPage = pageNum,
        };
    }

    // ---------------------------------- ToPaginatedFromPaginatedModel ------------------------------------------------

    /// <summary>
    /// Maps a <see cref="PaginatedModel{TodoListModel}"/> to a <see cref="Paginated{TodoList}"/>.
    /// </summary>
    public static Paginated<TodoList> ToPaginatedFromPaginatedModel(PaginatedModel<TodoListModel> model)
    {
        if (model == null)
        {
            return new Paginated<TodoList> { };
        }

        var items = model.Items;

        var itemsResult = items.Select(m => ToApiModelFromModel(m));

        return new Paginated<TodoList>
        {
            Items = itemsResult,
            TotalItems = model.TotalItems,
            ItemsPerPage = model.ItemsPerPage,
            CurrentPage = model.CurrentPage,
        };
    }

    /// <summary>
    /// Maps a <see cref="PaginatedModel{TaskModel}"/> to a <see cref="Paginated{TaskM}"/>.
    /// </summary>
    public static Paginated<TaskM> ToPaginatedFromPaginatedModel(PaginatedModel<TaskModel> model)
    {
        if (model == null)
        {
            return new Paginated<TaskM> { };
        }

        var items = model.Items;

        var itemsResult = items.Select(m => ToApiModelFromModel(m));

        return new Paginated<TaskM>
        {
            Items = itemsResult,
            TotalItems = model.TotalItems,
            ItemsPerPage = model.ItemsPerPage,
            CurrentPage = model.CurrentPage,
        };
    }
}
