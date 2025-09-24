using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApp.Helpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;
public class TaskController : Controller
{
    private readonly ITaskService service;

    public TaskController(ITaskService service)
    {
        this.service = service;
    }

    public async Task<IActionResult> Index(int todoListId)
    {
        var list = await this.service.GetAllAsync(todoListId);

        var res = list.Select(t => TodoListMapper.ToViewModelFromToDTOModel(t));
        return this.View(res);
    }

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

    [HttpGet]
    public IActionResult Create(int todoListId)
    {
        return this.View(new TaskViewModel { TodoListId = todoListId });
    }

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

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int todoListId, int id)
    {
        _ = await this.service.DeleteAsync(todoListId, id);
        return this.RedirectToAction(nameof(this.Index), new { todoListId = todoListId });
    }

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
