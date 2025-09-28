using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;

/// <summary>
/// Provides methods for interacting with the Task API endpoints.
/// Handles creating, retrieving, updating, and deleting tasks in a to-do list.
/// </summary>
public class TaskWebApiService : ITaskWebApiService
{
    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to communicate with the API.</param>
    public TaskWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /// <summary>
    /// Creates a new task in a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list to which the task belongs.</param>
    /// <param name="t">The task data to create.</param>
    /// <returns>The created <see cref="TaskM"/> object.</returns>
    public async Task<TaskM> AddAsync(int todoListId, TaskM t)
    {
        var newModel = TodoListMapperApi.ToModelFromApiModel(t);

        var response = await this.httpClient.PostAsJsonAsync($"api/TodoList/{todoListId}/Task", newModel);
        _ = response.EnsureSuccessStatusCode();

        var createdModel = await response.Content.ReadFromJsonAsync<TaskModel>();
        return TodoListMapperApi.ToApiModelFromModel(createdModel!);
    }

    /// <summary>
    /// Deletes a task by its identifier within a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list containing the task.</param>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns><c>true</c> if the deletion succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> DeleteAsync(int todoListId, int id)
    {
        var response = await this.httpClient.DeleteAsync(new Uri($"api/TodoList/{todoListId}/Task/{id}", UriKind.Relative));
        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Retrieves a paginated list of tasks for a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>A <see cref="Paginated{TaskM}"/> containing the list of tasks.</returns>
    public async Task<Paginated<TaskM>> GetAllAsync(int todoListId, int pageNum = 1, int pageSize = 5)
    {
        var tasks = await this.httpClient.GetFromJsonAsync<PaginatedModel<TaskModel>>($"api/TodoList/{todoListId}/Task?pageNum={pageNum}&pageSize={pageSize}");

        if (tasks == null)
        {
            return new Paginated<TaskM>() { };
        }

        var result = TodoListMapperApi.ToPaginatedFromPaginatedModel(tasks);

        return result;
    }

    /// <summary>
    /// Retrieves a task by its identifier within a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list containing the task.</param>
    /// <param name="id">The identifier of the task to retrieve.</param>
    /// <returns>
    /// The <see cref="TaskM"/> if found; otherwise, <c>null</c>.
    /// </returns>
    public async Task<TaskM?> GetByIdAsync(int todoListId, int id)
    {
        var task = await this.httpClient.GetFromJsonAsync<TaskModel>($"api/TodoList/{todoListId}/Task/{id}");

        if (task == null)
        {
            return null;
        }

        return TodoListMapperApi.ToApiModelFromModel(task);
    }

    /// <summary>
    /// Updates an existing task in a specified to-do list.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list containing the task.</param>
    /// <param name="t">The updated task data.</param>
    /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> UpdateAsync(int todoListId, TaskM t)
    {
        ArgumentNullException.ThrowIfNull(t);

        var newModel = TodoListMapperApi.ToModelFromApiModel(t);
        var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{todoListId}/Task/{newModel.Id}", newModel);

        return response.IsSuccessStatusCode;
    }
}
