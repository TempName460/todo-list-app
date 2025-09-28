namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents a tag that can be assigned to one or more tasks
/// for categorization and filtering purposes.
/// </summary>
public class TagModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the tag.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the tag.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
