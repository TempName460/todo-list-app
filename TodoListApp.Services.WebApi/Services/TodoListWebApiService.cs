using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;

/// <summary>
/// Provides methods for interacting with the TodoList API endpoints.
/// Handles creating, retrieving, updating, and deleting to-do lists.
/// </summary>
public class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to communicate with the API.</param>
    public TodoListWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /// <summary>
    /// Creates a new to-do list by sending a request to the API.
    /// </summary>
    /// <param name="t">The to-do list data to create.</param>
    /// <returns>The created <see cref="TodoList"/> object.</returns>
    public async Task<TodoList> AddAsync(TodoList t)
    {
        var newModel = TodoListMapperApi.ToModelFromApiModel(t);

        var response = await this.httpClient.PostAsJsonAsync("api/TodoList", newModel);
        _ = response.EnsureSuccessStatusCode();

        var createdModel = await response.Content.ReadFromJsonAsync<TodoListModel>();

        return TodoListMapperApi.ToApiModelFromModel(createdModel!);
    }

    /// <summary>
    /// Deletes a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns><c>true</c> if the deletion succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var response = await this.httpClient.DeleteAsync(new Uri($"api/TodoList/{id}", UriKind.Relative));
        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Retrieves a paginated list of to-do lists.
    /// </summary>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>A <see cref="Paginated{TodoList}"/> object containing the paginated to-do lists.</returns>
    public async Task<Paginated<TodoList>> GetAllAsync(int pageNum = 1, int pageSize = 5)
    {
        PaginatedModel<TodoListModel>? list = await this.httpClient.GetFromJsonAsync<PaginatedModel<TodoListModel>>($"api/TodoList?pageNum={pageNum}&pageSize={pageSize}");

        if (list == null)
        {
            return new Paginated<TodoList>() { };
        }

        var result = TodoListMapperApi.ToPaginatedFromPaginatedModel(list);

        return result;
    }

    /// <summary>
    /// Retrieves a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>
    /// The <see cref="TodoList"/> if found; otherwise, <c>null</c>.
    /// </returns>
    public async Task<TodoList?> GetByIdAsync(int id)
    {
        var res = await this.httpClient.GetFromJsonAsync<TodoListModel?>($"api/TodoList/{id}");

        if (res == null)
        {
            return null;
        }

        return TodoListMapperApi.ToApiModelFromModel(res);
    }

    /// <summary>
    /// Updates an existing to-do list by sending a request to the API.
    /// </summary>
    /// <param name="t">The updated to-do list data.</param>
    /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> UpdateAsync(TodoList t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var newModel = TodoListMapperApi.ToModelFromApiModel(t);
        var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{t.Id}", newModel);
        return response.IsSuccessStatusCode;
    }
}
