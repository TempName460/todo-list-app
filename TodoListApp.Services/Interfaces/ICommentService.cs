using TodoListApp.Services.Models;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines a contract for managing commentss within a task.
/// </summary>
public interface ICommentService
{
    /// <summary>
    /// Adds a new comment to the specified task.
    /// </summary>
    /// <param name="taskId">The ID of the task to which the comment belongs.</param>
    /// <param name="text">The content of the comment.</param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// The task result contains the created <see cref="Comment"/>.
    /// </returns>
    Task<Comment> AddAsync(int taskId, Comment model);

    /// <summary>
    /// Retrieves all comments associated with the specified task.
    /// </summary>
    /// <param name="taskId">The ID of the task whose comments are to be retrieved.</param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// The task result contains a collection of <see cref="Comment"/> objects.
    /// </returns>
    Task<IEnumerable<Comment>> GetAllAsync(int taskId);

    /// <summary>
    /// Deletes a comment by its unique identifier.
    /// </summary>
    /// <param name="commentId">The ID of the comment to delete.</param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// The task result contains <c>true</c> if the comment was successfully deleted; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> DeleteAsync(int commentId);

    /// <summary>
    /// Updates the text of an existing comment.
    /// </summary>
    /// <param name="commentId">The ID of the comment to update.</param>
    /// <param name="text">The new text for the comment.</param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// The task result contains <c>true</c> if the comment was successfully updated; otherwise, <c>false</c>.
    /// </returns>
    Task<bool> UpdateAsync(int commentId, Comment model);
}
