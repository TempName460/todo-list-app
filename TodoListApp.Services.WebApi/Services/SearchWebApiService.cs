using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;
public class SearchWebApiService : ISearchWebApiService
{
    private readonly HttpClient httpClient;

    public SearchWebApiService(HttpClient client)
    {
        this.httpClient = client;
    }

    public async Task<Paginated<TaskM>> SearchAsync(string? title, DateTime? createdFrom, DateTime? createdTo, DateTime? dueFrom, DateTime? dueTo, int pageNum, int pageSize)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrEmpty(title))
        {
            queryParams.Add($"title={Uri.EscapeDataString(title)}");
        }

        if (createdFrom.HasValue)
        {
            queryParams.Add($"createdFrom={createdFrom:O}");
        }

        if (createdTo.HasValue)
        {
            queryParams.Add($"createdTo={createdTo:O}");
        }

        if (dueFrom.HasValue)
        {
            queryParams.Add($"dueFrom={dueFrom:O}");
        }

        if (dueTo.HasValue)
        {
            queryParams.Add($"dueTo={dueTo:O}");
        }

        queryParams.Add($"pageNum={pageNum}");
        queryParams.Add($"pageSize={pageSize}");

        var url = "api/Search/search?" + string.Join("&", queryParams);

        var tasks = await this.httpClient.GetFromJsonAsync<PaginatedModel<TaskModel>>(url);

        if (tasks == null)
        {
            return new Paginated<TaskM>() { };
        }

        var result = TodoListMapperApi.ToPaginatedFromPaginatedModel(tasks);

        return result;
    }
}
