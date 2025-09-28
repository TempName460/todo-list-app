using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Models.Helpers;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.WebApi.Services;

/// <summary>
/// Provides a Web API client implementation for managing task assignments.
/// This service communicates with the API endpoints for assigning,
/// retrieving, updating, and removing user task assignments.
/// </summary>
public class TaskAssignmentWebApiService : ITaskAssignmentWebApiService
{
    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskAssignmentWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests to the Web API.</param>
    public TaskAssignmentWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /// <summary>
    /// Assigns a task to a user by sending a POST request to the API.
    /// </summary>
    /// <param name="taskId">The ID of the task to assign.</param>
    /// <param name="userId">The ID of the user to whom the task will be assigned.</param>
    /// <returns>The created <see cref="TaskAssignment"/> object.</returns>
    public async Task<TaskAssignment> AssignTaskAsync(int taskId, string userId)
    {
        var response = await this.httpClient.PostAsync($"api/User/{userId}/AssignedTask/{taskId}", null);

        var model = await response.Content.ReadFromJsonAsync<TaskAssignment>();
        return new TaskAssignment
        {
            TaskId = model!.TaskId,
            UserId = model.UserId,
        };
    }

    /// <summary>
    /// Retrieves a paginated list of tasks assigned to a specific user.
    /// </summary>
    /// <param name="userId">The ID of the user whose tasks are being retrieved.</param>
    /// <param name="isCompleted">Optional filter to retrieve only completed or active tasks.</param>
    /// <param name="sortBy">Optional field name to sort results (e.g., "Title", "DueDate").</param>
    /// <param name="pageNum">The page number to retrieve (default is 1).</param>
    /// <param name="pageSize">The number of items per page (default is 5).</param>
    /// <returns>A paginated collection of <see cref="TaskM"/> objects.</returns>
    public async Task<Paginated<TaskM>> GetAllAsync(string userId, bool? isCompleted = null, string? sortBy = null, int pageNum = 1, int pageSize = 5)
    {
        var url = $"api/User/{userId}/AssignedTask";
        var queryParams = new List<string>();
        if (isCompleted.HasValue)
        {
            queryParams.Add($"isCompleted={isCompleted}");
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            queryParams.Add($"sortBy={sortBy}");
        }

        queryParams.Add($"pageNum={pageNum}");
        queryParams.Add($"pageSize={pageSize}");

        if (queryParams.Any())
        {
            url += "?" + string.Join("&", queryParams);
        }

        var tasks = await this.httpClient.GetFromJsonAsync<PaginatedModel<TaskModel>>(url);

        if (tasks == null)
        {
            return new Paginated<TaskM>() { };
        }

        var result = TodoListMapperApi.ToPaginatedFromPaginatedModel(tasks);

        return result;
    }

    /// <summary>
    /// Removes a task assignment for a specific user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to unassign.</param>
    /// <param name="userId">The identifier of the user from whom the task will be unassigned.</param>
    /// <returns><c>true</c> if the unassignment succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> RemoveAsync(int taskId, string userId)
    {
        var response = await this.httpClient.DeleteAsync($"api/User/{userId}/AssignedTask/{taskId}");
        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Updates the completion status of a task assigned to a user.
    /// </summary>
    /// <param name="taskId">The identifier of the task to update.</param>
    /// <param name="userId">The identifier of the user who owns the task.</param>
    /// <param name="isCompleted">The new completion status of the task.</param>
    /// <returns><c>true</c> if the update succeeded; otherwise, <c>false</c>.</returns>
    public async Task<bool> UpdateTaskStatusAsync(int taskId, string userId, bool isCompleted)
    {
        var response = await this.httpClient.PutAsJsonAsync($"api/User/{userId}/AssignedTask/{taskId}/Status", new { IsCompleted = isCompleted });

        return response.IsSuccessStatusCode;
    }
}
