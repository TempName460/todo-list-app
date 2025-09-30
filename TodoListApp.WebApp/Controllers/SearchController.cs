using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Helpers;

namespace TodoListApp.WebApp.Controllers;
public class SearchController : Controller
{
    private readonly ISearchWebApiService service;

    public SearchController(ISearchWebApiService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? title, DateTime? createdFrom, DateTime? createdTo,
                                           DateTime? dueFrom, DateTime? dueTo,
                                           int pageNum = 1, int pageSize = 5)
    {
        var tasks = await this.service.SearchAsync(title, createdFrom, createdTo, dueFrom, dueTo, pageNum, pageSize);

        var result = TodoListMapper.ToPaginatedSearchTaskViewModel(tasks, title, createdFrom, createdTo, createdTo, dueFrom, pageNum, pageSize);

        return this.View(result);
    }
}
