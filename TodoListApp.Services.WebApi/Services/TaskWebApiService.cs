using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;
public class TaskWebApiService : ITaskService
{
    private readonly HttpClient httpClient;

    public TaskWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<TaskM> AddAsync(int todoListId, TaskM t)
    {
        var newModel = TodoListMapperApi.ToModelFromApiModel(t);

        var response = await this.httpClient.PostAsJsonAsync($"api/TodoList/{todoListId}/Task", newModel);
        _ = response.EnsureSuccessStatusCode();

        var createdModel = await response.Content.ReadFromJsonAsync<TaskModel>();
        return TodoListMapperApi.ToApiModelFromModel(createdModel!);
    }

    public async Task<bool> DeleteAsync(int todoListId, int id)
    {
        var response = await this.httpClient.DeleteAsync(new Uri($"api/TodoList/{todoListId}/Task/{id}", UriKind.Relative));
        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<TaskM>> GetAllAsync(int todoListId)
    {
        var tasks = await this.httpClient.GetFromJsonAsync<IEnumerable<TaskModel>>($"api/TodoList/{todoListId}/Task");

        if (tasks == null)
        {
            return Enumerable.Empty<TaskM>();
        }

        return tasks.Select(t => TodoListMapperApi.ToApiModelFromModel(t));
    }

    public async Task<TaskM?> GetByIdAsync(int todoListId, int id)
    {
        var task = await this.httpClient.GetFromJsonAsync<TaskModel>($"api/TodoList/{todoListId}/Task/{id}");

        if (task == null)
        {
            return null;
        }

        return TodoListMapperApi.ToApiModelFromModel(task);
    }

    public async Task<bool> UpdateAsync(int todoListId, TaskM t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var newModel = TodoListMapperApi.ToModelFromApiModel(t);
        var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{todoListId}/Task/{newModel.Id}", newModel);

        return response.IsSuccessStatusCode;
    }
}
