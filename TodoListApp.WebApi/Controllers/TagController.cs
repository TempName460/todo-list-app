using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing tags and retrieving tasks by tags.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class TagController : ControllerBase
{
    private readonly ITagService service;
    private readonly ILogger<TagController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TagController"/> class.
    /// </summary>
    /// <param name="service">The service that manages tag operations.</param>
    /// <param name="logger">The logger used for logging warnings and errors.</param>
    public TagController(ITagService service, ILogger<TagController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Retrieves all tags in the system.
    /// </summary>
    /// <returns>
    /// A list of <see cref="TagModel"/> objects.
    /// Returns <see cref="BadRequestObjectResult"/> if an error occurs during conversion.
    /// </returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagModel>>> GetAll()
    {
        try
        {
            var tags = await this.service.GetAllTagsAsync();
            return this.Ok(tags.Select(t => TodoListMapperApi.ToModelFromApiModel(t)));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing tag.");
            throw;
        }
    }

    /// <summary>
    /// Retrieves all tasks associated with a specific tag.
    /// </summary>
    /// <param name="tagId">The identifier of the tag.</param>
    /// <returns>
    /// A list of <see cref="TaskModel"/> objects linked to the specified tag.
    /// Returns <see cref="BadRequestObjectResult"/> if an error occurs during conversion.
    /// </returns>
    [HttpGet("{tagId}/Tasks")]
    public async Task<ActionResult<IEnumerable<TaskModel>>> GetTasksByTag(int tagId)
    {
        try
        {
            var tasks = await this.service.GetTaskFromTagAsync(tagId);
            return this.Ok(tasks.Select(t => TodoListMapperApi.ToModelFromApiModel(t)));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing task.");
            throw;
        }
    }
}
