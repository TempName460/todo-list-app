namespace TodoListApp.Services.Models;

/// <summary>
/// Represents a paginated collection of items of type <typeparamref name="T"/>.
/// Provides metadata such as total items, page size, and current page.
/// </summary>
/// <typeparam name="T">The type of items in the paginated collection.</typeparam>
public class Paginated<T>
{
    /// <summary>
    /// Gets or sets the collection of items for the current page.
    /// </summary>
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

    /// <summary>
    /// Gets or sets the total number of items across all pages.
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the number of items displayed per page.
    /// </summary>
    public int ItemsPerPage { get; set; }

    /// <summary>
    /// Gets or sets the current page number (1-based).
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Gets the total number of pages, calculated based on
    /// <see cref="TotalItems"/> and <see cref="ItemsPerPage"/>.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
}
