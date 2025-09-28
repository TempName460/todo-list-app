namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a paginated collection of to-do lists,
/// including paging metadata such as total items, items per page, and current page.
/// </summary>
public class PaginatedTodoListViewModel
{
    /// <summary>
    /// Gets or sets the collection of to-do list view models for the current page.
    /// </summary>
    public IEnumerable<TodoListViewModel> Items { get; set; } = Enumerable.Empty<TodoListViewModel>();

    /// <summary>
    /// Gets or sets the total number of to-do lists available (before pagination).
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the number of to-do lists displayed per page.
    /// </summary>
    public int ItemsPerPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets the total number of pages based on <see cref="TotalItems"/> and <see cref="ItemsPerPage"/>.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
}
