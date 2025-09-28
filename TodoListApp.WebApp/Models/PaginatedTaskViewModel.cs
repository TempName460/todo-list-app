namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a paginated collection of tasks that belong to a specific to-do list.
/// Includes paging information such as total items, page size, and current page.
/// </summary>
public class PaginatedTaskViewModel
{
    /// <summary>
    /// Gets or sets the collection of task view models for the current page.
    /// </summary>
    public IEnumerable<TaskViewModel> Items { get; set; } = Enumerable.Empty<TaskViewModel>();

    /// <summary>
    /// Gets or sets the total number of tasks available (before pagination).
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the number of tasks displayed per page.
    /// </summary>
    public int ItemsPerPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets or sets the ID of the to-do list to which these tasks belong.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets the total number of pages based on <see cref="TotalItems"/> and <see cref="ItemsPerPage"/>.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
}
