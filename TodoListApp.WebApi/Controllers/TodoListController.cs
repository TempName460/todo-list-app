using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Helpers;
using TodoListApp.WebApi.Models;

namespace TodoListApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListService service;
    private readonly ILogger<TodoListController> logger;

    public TodoListController(ITodoListService service, ILogger<TodoListController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    // Create
    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create(TodoListCreateModel? model)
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

            var newModel = await this.service.AddAsync(TodoListMapperApi.ToApiModelFromCreateModel(model));
            return this.CreatedAtAction(nameof(this.GetById), new { id = newModel.Id }, newModel);
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (ArgumentException exception)
        {
            this.logger.LogWarning(exception, "Validation error while creating a todo list.");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while creating todo list");
            throw;
        }
    }

    // Read
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAll()
    {
        try
        {
            var lists = await this.service.GetAllAsync();
            return this.Ok(lists.Select(list => TodoListMapperApi.ToModelFromApiModel(list)).ToList());
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing todo lists");
            throw;
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoListModel>> GetById(int id)
    {
        try
        {
            var list = await this.service.GetByIdAsync(id);

            if (list is null)
            {
                return this.NotFound();
            }

            return this.Ok(TodoListMapperApi.ToModelFromApiModel(list));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing todo lists");
            throw;
        }
    }

    // Update
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, TodoListModel model)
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

            var res = await this.service.UpdateAsync(TodoListMapperApi.ToApiModelFromModel(model));

            return res ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while updating todo list");
            throw;
        }
    }

    // Delete
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var res = await this.service.DeleteAsync(id);

            return res ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while deleting todo list");
            throw;
        }
    }
}
