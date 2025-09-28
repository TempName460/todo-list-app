using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Helpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// MVC controller responsible for managing to-do lists in the web application.
/// Provides actions for viewing, creating, editing, and deleting to-do lists.
/// </summary>
public class TodoListController : Controller
{
    private readonly ITodoListWebApiService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="service">The to-do list Web API service.</param>
    public TodoListController(ITodoListWebApiService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Displays a paginated list of to-do lists (US01).
    /// </summary>
    /// <param name="pageNum">The page number to display (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>The <see cref="IActionResult"/> representing the list view.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int pageNum = 1, int pageSize = 5)
    {
        var lists = await this.service.GetAllAsync(pageNum, pageSize);

        var result = TodoListMapper.ToPaginatedTodoListViewModel(lists);

        return this.View(result);
    }

    /// <summary>
    /// Displays the form for creating a new to-do list (US02).
    /// </summary>
    /// <returns>The <see cref="IActionResult"/> representing the create view.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return this.View();
    }

    /// <summary>
    /// Handles the creation of a new to-do list (US02).
    /// </summary>
    /// <param name="model">The to-do list view model containing the data to create.</param>
    /// <returns>Redirects to the <see cref="Index"/> action upon success.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(TodoListViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var dtoModel = TodoListMapper.ToDTOModelFromViewModel(model);
        _ = await this.service.AddAsync(dtoModel);
        return this.RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the confirmation view for deleting a to-do list (US03).
    /// </summary>
    /// <param name="id">The ID of the to-do list to delete.</param>
    /// <returns>The <see cref="IActionResult"/> representing the delete view.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var list = await this.service.GetByIdAsync(id);
        if (list == null)
        {
            return this.NotFound();
        }

        return this.View(TodoListMapper.ToViewModelFromToDTOModel(list));
    }

    /// <summary>
    /// Confirms and executes the deletion of a to-do list (US03).
    /// </summary>
    /// <param name="id">The ID of the to-do list to delete.</param>
    /// <returns>Redirects to the <see cref="Index"/> action after deletion.</returns>
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        _ = await this.service.DeleteAsync(id);
        return this.RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the form for editing an existing to-do list (US04).
    /// </summary>
    /// <param name="id">The ID of the to-do list to edit.</param>
    /// <returns>The <see cref="IActionResult"/> representing the edit view.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var list = await this.service.GetByIdAsync(id);
        if (list == null)
        {
            return this.NotFound();
        }

        return this.View(TodoListMapper.ToViewModelFromToDTOModel(list));
    }

    /// <summary>
    /// Handles the update of an existing to-do list (US04).
    /// </summary>
    /// <param name="model">The to-do list view model with updated values.</param>
    /// <returns>Redirects to the <see cref="Index"/> action upon success.</returns>
    [HttpPost]
    public async Task<IActionResult> Edit(TodoListViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var newModel = TodoListMapper.ToDTOModelFromViewModel(model);

        _ = await this.service.UpdateAsync(newModel);
        return this.RedirectToAction("Index");
    }
}
