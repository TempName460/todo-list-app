using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Provides endpoints for managing tags associated with tasks.
/// </summary>
[Route("api/Task/{taskId}/Tag")]
[ApiController]
public class TaskTagController : ControllerBase
{
    private readonly ITagService service;
    private readonly ILogger<TaskTagController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTagController"/> class.
    /// </summary>
    /// <param name="service">The service that manages tag operations.</param>
    /// <param name="logger">The logger used for logging warnings and errors.</param>
    public TaskTagController(ITagService service, ILogger<TaskTagController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    /// <summary>
    /// Retrieves all tags assigned to a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <returns>
    /// A list of <see cref="TagModel"/> objects associated with the task.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> GetTags(int taskId)
    {
        try
        {
            var list = await this.service.GetTagsForTaskAsync(taskId);

            return this.Ok(list.Select(t => TodoListMapperApi.ToModelFromApiModel(t)));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while listing tag");
            throw;
        }
    }

    /// <summary>
    /// Adds a new tag to a specific task.
    /// If the tag does not exist, it will be created.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="model">The tag model containing the name of the tag.</param>
    /// <returns>
    /// The created <see cref="TagModel"/> object.
    /// </returns>
    [HttpPost]
    public async Task<ActionResult<TagModel>> AddTag(int taskId, TagModel model)
    {
        try
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            var tag = await this.service.AddAsync(taskId, model.Name);
            return this.Ok(TodoListMapperApi.ToModelFromApiModel(tag));
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while adding tag");
            throw;
        }
    }

    /// <summary>
    /// Removes a tag assignment from a specific task.
    /// </summary>
    /// <param name="taskId">The identifier of the task.</param>
    /// <param name="tagId">The identifier of the tag to remove.</param>
    /// <returns>
    /// <see cref="NoContentResult"/> if the tag was removed successfully;
    /// <see cref="NotFoundResult"/> if no such tag assignment exists.
    /// </returns>
    [HttpDelete("{tagId}")]
    public async Task<IActionResult> RemoveTag(int taskId, int tagId)
    {
        try
        {
            var removed = await this.service.DeleteAsync(taskId, tagId);
            return removed ? this.NoContent() : this.NotFound();
        }
        catch (ArgumentNullException exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while converting a model");
            return this.BadRequest(exception.Message);
        }
        catch (Exception exception)
        {
            this.logger.LogWarning(exception, "Unexpected error while removing tag");
            throw;
        }
    }
}
