using TodoListApp.Services.Database.Entities;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Helpers;

/// <summary>
/// Provides mapping methods to convert between database entities
/// and service layer models for TodoLists, Tasks, TaskAssignments, and Tags.
/// </summary>
public static class TodoListMapper
{
    // ----------------------- ToModel -----------------------------------------------------------------------------

    /// <summary>
    /// Maps a <see cref="TodoListEntity"/> to a <see cref="TodoList"/> model.
    /// </summary>
    /// <param name="todoListEntity">The database entity to map.</param>
    /// <returns>A mapped <see cref="TodoList"/> model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="todoListEntity"/> is null.</exception>
    public static TodoList ToModel(TodoListEntity todoListEntity)
    {
        ArgumentNullException.ThrowIfNull(todoListEntity);

        return new TodoList
        {
            Id = todoListEntity.Id,
            Title = todoListEntity.Title,
            Description = todoListEntity.Description,
            StartDate = todoListEntity.StartDate,
        };
    }

    /// <summary>
    /// Maps a <see cref="TaskEntity"/> to a <see cref="TaskM"/> model.
    /// </summary>
    /// <param name="taskEntity">The database entity to map.</param>
    /// <returns>A mapped <see cref="TaskM"/> model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="taskEntity"/> is null.</exception>
    public static TaskM ToModel(TaskEntity taskEntity)
    {
        ArgumentNullException.ThrowIfNull(taskEntity);

        return new TaskM
        {
            Id = taskEntity.Id,
            Title = taskEntity.Title,
            Description = taskEntity.Description,
            StartDate = taskEntity.StartDate,
            EndDate = taskEntity.EndDate,
            //TaskStatusId = taskEntity.TaskStatusId,
            IsCompleted = taskEntity.IsCompleted,
            TodoListId = taskEntity.TodoListId,
        };
    }

    /// <summary>
    /// Maps a <see cref="TaskAssignmentEntity"/> to a <see cref="TaskAssignment"/> model.
    /// </summary>
    /// <param name="entity">The database entity to map.</param>
    /// <returns>A mapped <see cref="TaskAssignment"/> model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity"/> is null.</exception>
    public static TaskAssignment ToModel(TaskAssignmentEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new TaskAssignment
        {
            Id = entity.Id,
            TaskId = entity.TaskId,
            UserId = entity.UserId,
        };
    }

    /// <summary>
    /// Maps a <see cref="TagEntity"/> to a <see cref="Tag"/> model.
    /// </summary>
    /// <param name="tag">The database entity to map.</param>
    /// <returns>A mapped <see cref="Tag"/> model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="tag"/> is null.</exception>
    public static Tag ToModel(TagEntity tag)
    {
        ArgumentNullException.ThrowIfNull(tag);

        return new Tag
        {
            Id = tag.Id,
            Name = tag.Name,
        };
    }

    /// <summary>
    /// Maps a <see cref="CommentEntity"/> to a <see cref="Comment"/> model.
    /// </summary>
    /// <param name="entity">The database entity to map.</param>
    /// <returns>A mapped <see cref="Comment"/> model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="tag"/> is null.</exception>
    public static Comment ToModel(CommentEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Comment
        {
            Id = entity.Id,
            Description = entity.Description,
            StartDate = entity.StartDate,
            UpdatedDate = entity.UpdatedDate,
            TaskId = entity.TaskId,
        };
    }

    // ------------------- ToEntity ---------------------------------------------------------------------------------------

    /// <summary>
    /// Maps a <see cref="TodoList"/> model to a <see cref="TodoListEntity"/>.
    /// </summary>
    /// <param name="todoList">The model to map.</param>
    /// <returns>A mapped <see cref="TodoListEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="todoList"/> is null.</exception>
    public static TodoListEntity ToEntity(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return new TodoListEntity
        {
            Id = todoList.Id,
            Title = todoList.Title,
            Description = todoList.Description,
            StartDate = todoList.StartDate,
        };
    }

    /// <summary>
    /// Maps a <see cref="TaskM"/> model to a <see cref="TaskEntity"/>.
    /// </summary>
    /// <param name="taskModel">The model to map.</param>
    /// <returns>A mapped <see cref="TaskEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="taskModel"/> is null.</exception>
    public static TaskEntity ToEntity(TaskM taskModel)
    {
        ArgumentNullException.ThrowIfNull(taskModel);

        return new TaskEntity
        {
            Id = taskModel.Id,
            Title = taskModel.Title,
            Description = taskModel.Description,
            StartDate = taskModel.StartDate,
            EndDate = taskModel.EndDate,
            IsCompleted = taskModel.IsCompleted,
            TodoListId = taskModel.TodoListId,
        };
    }

    /// <summary>
    /// Maps a <see cref="TaskAssignment"/> model to a <see cref="TaskAssignmentEntity"/>.
    /// </summary>
    /// <param name="model">The model to map.</param>
    /// <returns>A mapped <see cref="TaskAssignmentEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="model"/> is null.</exception>
    public static TaskAssignmentEntity ToEntity(TaskAssignment model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TaskAssignmentEntity
        {
            Id = model.Id,
            TaskId = model.TaskId,
            UserId = model.UserId,
        };
    }

    /// <summary>
    /// Maps a <see cref="Tag"/> model to a <see cref="TagEntity"/>.
    /// </summary>
    /// <param name="model">The model to map.</param>
    /// <returns>A mapped <see cref="TagEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="model"/> is null.</exception>
    public static TagEntity ToEntity(Tag model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new TagEntity
        {
            Id = model.Id,
            Name = model.Name,
        };
    }

    /// <summary>
    /// Maps a <see cref="Comment"/> model to a <see cref="CommentEntity"/>.
    /// </summary>
    /// <param name="model">The model to map.</param>
    /// <returns>A mapped <see cref="CommentEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="model"/> is null.</exception>
    public static CommentEntity ToEntity(Comment model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new CommentEntity
        {
            Id = model.Id,
            Description = model.Description,
            StartDate = model.StartDate,
            UpdatedDate = model.UpdatedDate,
            TaskId = model.TaskId,
        };
    }

    // ------------------------- Utilities -------------------------------------------------------------------------

    /// <summary>
    /// Applies changes from a <see cref="TaskM"/> model to an existing <see cref="TaskEntity"/>.
    /// </summary>
    /// <param name="entity">The target entity to update.</param>
    /// <param name="model">The model containing the new values.</param>
    public static void ApplyChanges(TaskEntity entity, TaskM model)
    {
        entity.Title = model.Title;
        entity.Description = model.Description;
        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;
        entity.IsCompleted = model.IsCompleted;
        entity.TodoListId = model.TodoListId;
    }

    /// <summary>
    /// Applies changes from a <see cref="Comment"/> model to an existing <see cref="CommentEntity"/>.
    /// </summary>
    /// <param name="entity">The target entity to update.</param>
    /// <param name="model">The model containing the new values.</param>
    public static void ApplyChanges(CommentEntity entity, Comment model)
    {
        entity.Id = model.Id;
        entity.Description = model.Description;
        entity.UpdatedDate = model.UpdatedDate;
        entity.TaskId = model.TaskId;
    }

    /// <summary>
    /// Creates a new <see cref="TaskTagEntity"/> linking a task and a tag.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="tagId">The identifier of the tag.</param>
    /// <returns>A new <see cref="TaskTagEntity"/> representing the relationship.</returns>
    public static TaskTagEntity CreateTaskTagEntity(int taskId, int tagId)
    {
        ArgumentNullException.ThrowIfNull(taskId);
        ArgumentNullException.ThrowIfNull(tagId);

        return new TaskTagEntity
        {
            TaskId = taskId,
            TagId = tagId,
        };
    }
}
