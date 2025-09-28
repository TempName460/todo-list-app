using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing to-do lists.
/// Supports CRUD operations and pagination.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListService service;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The service that manages to-do list operations.</param>
    /// <param name="logger">The logger used for logging warnings and errors.</param>
    public TodoListController(ITodoListService service, ILogger<TodoListController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Creates a new to-do list.
    /// </summary>
    /// <param name="model">The model containing to-do list details.</param>
    /// <returns>
    /// A <see cref="CreatedAtActionResult"/> containing the created to-do list,
    /// or <see cref="BadRequestObjectResult"/> if validation fails.
    /// </returns>
    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create(TodoListCreateModel model)
    {
        try
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var newModel = await this.service.AddAsync(TodoListMapperApi.ToApiModelFromCreateModel(model));

            var result = TodoListMapperApi.ToModelFromApiModel(newModel);

            return this.CreatedAtAction(nameof(this.GetById), new { id = result.Id }, result);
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

    /// <summary>
    /// Retrieves all to-do lists with pagination.
    /// </summary>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>
    /// A paginated list of <see cref="TodoListModel"/> objects.
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedModel<TodoListModel>>> GetAll([FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
    {
        try
        {
            if (pageNum <= 0 || pageSize <= 0)
            {
                return this.BadRequest("Page number and page size can not be lower than zero.");
            }

            var lists = await this.service.GetAllAsync();

            if (lists == null)
            {
                throw new InvalidOperationException("GetAllAsync returned null");
            }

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
            this.logger.LogError(exception, "Error in GetAll");
            return this.StatusCode(500, $"Internal server error: {exception.Message}");
        }
    }

    /// <summary>
    /// Retrieves a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>
    /// The to-do list if found, or <see cref="NotFoundResult"/> if not found.
    /// </returns>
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

    /// <summary>
    /// Updates an existing to-do list.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <param name="model">The updated to-do list model.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if the update succeeded;
    /// <see cref="NotFoundResult"/> if the to-do list was not found.
    /// </returns>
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

    /// <summary>
    /// Deletes a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if deletion succeeded;
    /// <see cref="NotFoundResult"/> if the to-do list was not found.
    /// </returns>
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
