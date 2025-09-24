using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Helpers;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

public class TodoListController : Controller
{
    private readonly ITodoListService service;

    public TodoListController(ITodoListService service)
    {
        this.service = service;
    }

    // US01 - View a list of my to-do lists
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var lists = await this.service.GetAllAsync();

        var models = lists.Select(l => TodoListMapper.ToViewModelFromToDTOModel(l));

        return this.View(models);
    }

    // US02 - Add a new to-do list
    [HttpGet]
    public IActionResult Create()
    {
        return this.View();
    }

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

    // US03 - Delete a to-do list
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

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        _ = await this.service.DeleteAsync(id);
        return this.RedirectToAction("Index");
    }

    // US04 - Edit a to-do list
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
