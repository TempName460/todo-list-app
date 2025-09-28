using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for searching tasks with filtering and pagination.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class SearchController : ControllerBase
{
    private readonly ISearchService service;
    private readonly ILogger<SearchController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchController"/> class.
    /// </summary>
    /// <param name="taskService">The search service used to query tasks.</param>
    /// <param name="logger">The logger used for logging warnings and errors.</param>
    public SearchController(ISearchService taskService, ILogger<SearchController> logger)
    {
        this.service = taskService;
        this.logger = logger;
    }

    /// <summary>
    /// Searches tasks based on optional filters (title, creation date range, due date range)
    /// and returns results with pagination.
    /// </summary>
    /// <param name="title">Optional title filter (partial match).</param>
    /// <param name="createdFrom">Optional start date for task creation.</param>
    /// <param name="createdTo">Optional end date for task creation.</param>
    /// <param name="dueFrom">Optional start date for task due date.</param>
    /// <param name="dueTo">Optional end date for task due date.</param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>
    /// A paginated list of tasks matching the specified filters.
    /// Returns <see cref="BadRequestObjectResult"/> if the request is invalid.
    /// </returns>
    [HttpGet("search")]
    public async Task<ActionResult<PaginatedModel<TaskModel>>> Search([FromQuery] string? title, [FromQuery] DateTime? createdFrom, [FromQuery] DateTime? createdTo, [FromQuery] DateTime? dueFrom, [FromQuery] DateTime? dueTo, [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
    {
        try
        {
            var lists = await this.service.SearchAsync(title, createdFrom, createdTo, dueFrom, dueTo);
            int totalCount = lists.Count();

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
}
