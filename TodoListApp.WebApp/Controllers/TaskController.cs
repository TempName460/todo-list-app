using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Helpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// MVC controller for managing tasks within a specific to-do list.
/// Provides actions for viewing, creating, editing, and deleting tasks.
/// </summary>
public class TaskController : Controller
{
    private readonly ITaskWebApiService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskController"/> class.
    /// </summary>
    /// <param name="service">The task Web API service.</param>
    public TaskController(ITaskWebApiService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Displays a paginated list of tasks for a given to-do list.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list.</param>
    /// <param name="pageNum">The page number to display (default is 1).</param>
    /// <param name="pageSize">The number of tasks per page (default is 5).</param>
    /// <returns>The <see cref="IActionResult"/> representing the task list view.</returns>
    public async Task<IActionResult> Index(int todoListId, int pageNum = 1, int pageSize = 5)
    {
        var list = await this.service.GetAllAsync(todoListId, pageNum, pageSize);

        var res = TodoListMapper.ToPaginatedTaskViewModel(list);
        return this.View(res);
    }

    /// <summary>
    /// Displays the details of a specific task.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list.</param>
    /// <param name="id">The ID of the task.</param>
    /// <returns>The <see cref="IActionResult"/> representing the task details view.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int todoListId, int id)
    {
        var model = await this.service.GetByIdAsync(todoListId, id);
        if (model == null)
        {
            return this.NotFound();
        }

        return this.View(TodoListMapper.ToViewModelFromToDTOModel(model));
    }

    /// <summary>
    /// Displays the task creation form.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list where the task will be created.</param>
    /// <returns>The <see cref="IActionResult"/> representing the create view.</returns>
    [HttpGet]
    public IActionResult Create(int todoListId)
    {
        return this.View(new TaskViewModel { TodoListId = todoListId });
    }

    /// <summary>
    /// Handles task creation submission.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list where the task will be added.</param>
    /// <param name="model">The task view model containing task data.</param>
    /// <returns>Redirects to the <see cref="Index"/> action upon success.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(int todoListId, TaskViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        var newModel = TodoListMapper.ToDTOModelFromViewModel(model);

        _ = await this.service.AddAsync(todoListId, newModel);
        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }

    /// <summary>
    /// Displays a confirmation view for deleting a task.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list.</param>
    /// <param name="id">The ID of the task to delete.</param>
    /// <returns>The <see cref="IActionResult"/> representing the delete confirmation view.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int todoListId, int id)
    {
        var model = await this.service.GetByIdAsync(todoListId, id);

        if (model == null)
        {
            return this.NotFound();
        }

        return this.View(TodoListMapper.ToViewModelFromToDTOModel(model));
    }

    /// <summary>
    /// Confirms and executes task deletion.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list.</param>
    /// <param name="id">The ID of the task to delete.</param>
    /// <returns>Redirects to the <see cref="Index"/> action after deletion.</returns>
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int todoListId, int id)
    {
        _ = await this.service.DeleteAsync(todoListId, id);
        return this.RedirectToAction(nameof(this.Index), new { todoListId = todoListId });
    }

    /// <summary>
    /// Displays the edit form for a specific task.
    /// </summary>
    /// <param name="todoListid">The ID of the to-do list.</param>
    /// <param name="id">The ID of the task to edit.</param>
    /// <returns>The <see cref="IActionResult"/> representing the edit view.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int todoListid, int id)
    {
        var list = await this.service.GetByIdAsync(todoListid, id);
        if (list == null)
        {
            return this.NotFound();
        }

        return this.View(TodoListMapper.ToViewModelFromToDTOModel(list));
    }

    /// <summary>
    /// Handles task update submission.
    /// </summary>
    /// <param name="todoListId">The ID of the to-do list containing the task.</param>
    /// <param name="model">The task view model with updated data.</param>
    /// <returns>Redirects to the <see cref="Index"/> action upon success.</returns>
    [HttpPost]
    public async Task<IActionResult> Edit(int todoListId, TaskViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var newModel = TodoListMapper.ToDTOModelFromViewModel(model);

        _ = await this.service.UpdateAsync(todoListId, newModel);
        return this.RedirectToAction(nameof(this.Index), new { todoListId = model.TodoListId });
    }
}
