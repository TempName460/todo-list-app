using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

[Route("api/TodoList/{todoListId}/[controller]")]
[ApiController]
public class TaskController : ControllerBase
{
    private readonly ITaskService service;
    private readonly ILogger<TaskController> logger;

    public TaskController(ITaskService service, ILogger<TaskController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    // Create
    [HttpPost]
    public async Task<ActionResult<TaskModel>> Create(int todoListId, TaskCreateModel model)
    {
        try
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var apiModel = TodoListMapperApi.ToApiModelFromCreateModel(model);
            apiModel.TodoListId = todoListId;

            var newModel = await this.service.AddAsync(todoListId, apiModel);
            return this.CreatedAtAction(nameof(this.GetById), new { todoListId, id = newModel.Id }, newModel);
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (ArgumentException exception)
        {
            this.logger.LogWarning(exception, "Validation error while creating a task.");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while creating a task");
            throw;
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetAll(int todoListId)
    {
        try
        {
            var lists = await this.service.GetAllAsync(todoListId);
            return this.Ok(lists.Select(t => TodoListMapperApi.ToModelFromApiModel(t)));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing task");
            throw;
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskModel>> GetById(int todoListId, int id)
    {
        try
        {
            var model = await this.service.GetByIdAsync(todoListId, id);

            if (model == null)
            {
                return this.NotFound();
            }

            return this.Ok(TodoListMapperApi.ToModelFromApiModel(model));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while getting task");
            throw;
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<bool>> Update(int todoListId, int id, TaskModel model)
    {
        try
        {
            if (model == null)
            {
                return this.BadRequest("Request body can not be null");
            }

            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            if (model.Id != id)
            {
                return this.BadRequest();
            }

            var apiModel = TodoListMapperApi.ToApiModelFromModel(model);
            apiModel.TodoListId = todoListId;

            var res = await this.service.UpdateAsync(todoListId, apiModel);

            return res ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while updating task.");
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> Delete(int todoListId, int id)
    {
        try
        {
            var res = await this.service.DeleteAsync(todoListId, id);

            return res ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while deleting task");
            throw;
        }
    }
}
