using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;
[Route("api/Task/{taskId}/[controller]")]
[ApiController]
public class CommentController : ControllerBase
{
    private readonly ICommentService service;
    private readonly ILogger<CommentController> logger;

    public CommentController(ICommentService service, ILogger<CommentController> logger)
    {
        this.service = service;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<Paginated<CommentModel>>> GetAll(int taskId, [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
    {
        try
        {
            var lists = await this.service.GetAllAsync(taskId);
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

    [HttpPost]
    public async Task<IActionResult> Create(int taskId, CommentCreateModel model)
    {
        try
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var apiModel = TodoListMapperApi.ToApiModelFromCreateModel(model);
            apiModel.TaskId = taskId;

            var newModel = await this.service.AddAsync(taskId, apiModel);
            return this.CreatedAtAction(nameof(this.GetAll), new { taskId }, newModel);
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int taskId, CommentModel model)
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

            if (model.TaskId != taskId)
            {
                return this.BadRequest();
            }

            var apiModel = TodoListMapperApi.ToApiModelFromModel(model);
            model.TaskId = taskId;

            var res = await this.service.UpdateAsync(taskId, apiModel);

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

    [HttpDelete("{commentId}")]
    public async Task<IActionResult> Delete(int commentId)
    {
        try
        {
            var res = await this.service.DeleteAsync(commentId);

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
