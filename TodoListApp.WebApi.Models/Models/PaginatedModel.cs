namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents a generic paginated response model for API endpoints.
/// </summary>
/// <typeparam name="T">The type of the items contained in the paginated result.</typeparam>
public class PaginatedModel<T>
{
    /// <summary>
    /// Gets or sets the collection of items on the current page.
    /// </summary>
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

    /// <summary>
    /// Gets or sets the total number of items available across all pages.
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the number of items displayed per page.
    /// </summary>
    public int ItemsPerPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number (1-based index).
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets the total number of pages based on <see cref="TotalItems"/> and <see cref="ItemsPerPage"/>.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
}
