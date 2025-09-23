using TodoListApp.Services.Database.Entities;
using TodoListApp.Services.Models;

namespace TodoListApp.Services.Database.Helpers;
public static class TodoListMapper
{
    // ToModel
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

    public static TaskModel ToModel(TaskEntity taskEntity)
    {
        ArgumentNullException.ThrowIfNull(taskEntity);

        return new TaskModel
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

    // ToEntity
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

    public static TaskEntity ToEntity(TaskModel taskModel)
    {
        ArgumentNullException.ThrowIfNull(taskModel);

        return new TaskEntity
        {
            Id = taskModel.Id,
            Title = taskModel.Title,
            Description = taskModel.Description,
            StartDate = taskModel.StartDate,
            EndDate = taskModel.EndDate,
            //TaskStatusId = taskModel.TaskStatusId,
            IsCompleted = taskModel.IsCompleted,
            TodoListId = taskModel.TodoListId,
        };
    }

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

    // Applying changes
    public static void ApplyChanges(TaskEntity entity, TaskModel model)
    {
        entity.Title = model.Title;
        entity.Description = model.Description;
        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;
        //entity.TaskStatusId = model.TaskStatusId;
        entity.IsCompleted = model.IsCompleted;
        entity.TodoListId = model.TodoListId;
    }
}
