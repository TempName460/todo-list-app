using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing tasks within a specific to-do list.
/// Supports CRUD operations and pagination.
/// </summary>
[Route("api/TodoList/{todoListId}/[controller]")]
[ApiController]
public class TaskController : ControllerBase
{
    private readonly ITaskService service;
    private readonly ILogger<TaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskController"/> class.
    /// </summary>
    /// <param name="service">The task service that handles business logic.</param>
    /// <param name="logger">The logger used for tracking warnings and errors.</param>
    public TaskController(ITaskService service, ILogger<TaskController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Creates a new task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list the task belongs to.</param>
    /// <param name="model">The model containing task details.</param>
    /// <returns>
    /// A <see cref="CreatedAtActionResult"/> with the created task,
    /// or <see cref="BadRequestObjectResult"/> if validation fails.
    /// </returns>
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

    /// <summary>
    /// Retrieves all tasks for a given to-do list with pagination.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>
    /// A paginated list of <see cref="TaskModel"/> objects.
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedModel<TaskModel>>> GetAll(int todoListId, [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
    {
        try
        {
            if (pageNum <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size can not be lower than zero.");
            }

            var lists = await this.service.GetAllAsync(todoListId);
            var totalCount = lists.Count();

            var pagedList = lists
                .Skip((pageNum - 1) * pageSize)
                .Take(pageSize)
                .Select(list => TodoListMapperApi.ToModelFromApiModel(list))
                .ToList();

            var result = TodoListMapperApi.CreatePaginatedReponse(pagedList, totalCount, pageSize, pageNum);

            return this.Ok(result);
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

    /// <summary>
    /// Retrieves a specific task by its identifier within the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task.</param>
    /// <returns>
    /// The task if found, or <see cref="NotFoundResult"/> if not found.
    /// </returns>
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

    /// <summary>
    /// Updates an existing task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task to update.</param>
    /// <param name="model">The updated task model.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if update succeeded;
    /// <see cref="NotFoundResult"/> if task not found.
    /// </returns>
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

    /// <summary>
    /// Deletes a task by its identifier from the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if deletion succeeded;
    /// <see cref="NotFoundResult"/> if task not found.
    /// </returns>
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
