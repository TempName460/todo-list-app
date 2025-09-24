using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;

public class TodoListWebApiService : ITodoListService
{
    private readonly HttpClient httpClient;

    public TodoListWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<TodoList> AddAsync(TodoList t)
    {
        var newModel = TodoListMapperApi.ToModelFromApiModel(t);

        var response = await this.httpClient.PostAsJsonAsync("api/TodoList", newModel);
        _ = response.EnsureSuccessStatusCode();

        var createdModel = await response.Content.ReadFromJsonAsync<TodoListModel>();

        return TodoListMapperApi.ToApiModelFromModel(createdModel!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await this.httpClient.DeleteAsync(new Uri($"api/TodoList/{id}", UriKind.Relative));
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<TodoList>> GetAllAsync()
    {
        IEnumerable<TodoListModel>? list = await this.httpClient.GetFromJsonAsync<IEnumerable<TodoListModel>>("api/TodoList");

        if (list == null)
        {
            return Enumerable.Empty<TodoList>();
        }

        return list.Select(l => TodoListMapperApi.ToApiModelFromModel(l));
    }

    public async Task<TodoList?> GetByIdAsync(int id)
    {
        var res = await this.httpClient.GetFromJsonAsync<TodoListModel?>($"api/TodoList/{id}");

        if (res == null)
        {
            return null;
        }

        return TodoListMapperApi.ToApiModelFromModel(res);
    }

    public async Task<bool> UpdateAsync(TodoList t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var newModel = TodoListMapperApi.ToModelFromApiModel(t);
        var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{t.Id}", newModel);
        return response.IsSuccessStatusCode;
    }
}
