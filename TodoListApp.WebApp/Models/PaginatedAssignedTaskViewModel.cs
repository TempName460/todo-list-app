namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a paginated collection of assigned tasks for a specific user,
/// including filtering, sorting, and paging information.
/// </summary>
public class PaginatedAssignedTaskViewModel
{
    /// <summary>
    /// Gets or sets the collection of assigned task view models.
    /// </summary>
    public IEnumerable<TaskViewModel> Items { get; set; } = Enumerable.Empty<TaskViewModel>();

    /// <summary>
    /// Gets or sets the total number of items available (before pagination).
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the number of items displayed per page.
    /// </summary>
    public int ItemsPerPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets or sets the ID of the to-do list associated with these tasks.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets the total number of pages based on <see cref="TotalItems"/> and <see cref="ItemsPerPage"/>.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);

    /// <summary>
    /// Gets or sets the user ID for whom the tasks are assigned.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional filter for task completion status.
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets an optional sort parameter (e.g., by Title or Due Date).
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Gets or sets the page number requested for pagination.
    /// </summary>
    public int PageNum { get; set; }

    /// <summary>
    /// Gets or sets the page size requested for pagination.
    /// </summary>
    public int PageSize { get; set; }
}
