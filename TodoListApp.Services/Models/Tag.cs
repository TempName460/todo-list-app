namespace TodoListApp.Services.Models;

/// <summary>
/// Represents a tag that can be associated with one or more tasks.
/// Tags are used to categorize and organize tasks.
/// </summary>
public class Tag
{
    /// <summary>
    /// Gets or sets the unique identifier of the tag.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
