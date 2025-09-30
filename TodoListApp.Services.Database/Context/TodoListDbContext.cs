using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Entities;

namespace TodoListApp.Services.Database.Context;

/// <summary>
/// Represents the database context for the to-do list application.
/// Inherits from <see cref="DbContext"/> and provides access to the application's entities.
/// </summary>
public class TodoListDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDbContext"/> class
    /// with the specified options.
    /// </summary>
    /// <param name="options">The options to configure the database context.</param>
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    /// <summary>`
    /// Gets the <see cref="DbSet{TEntity}"/> representing the to-do lists.
    /// </summary>
    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> representing the tasks.
    /// </summary>
    public DbSet<TaskEntity> Tasks => this.Set<TaskEntity>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> representing the task assignments.
    /// </summary>
    public DbSet<TaskAssignmentEntity> TaskAssignments => this.Set<TaskAssignmentEntity>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> representing the task-tag relationships.
    /// </summary>
    public DbSet<TaskTagEntity> TaskTags => this.Set<TaskTagEntity>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> representing the tags.
    /// </summary>
    public DbSet<TagEntity> Tags => this.Set<TagEntity>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> representing the tags.
    /// </summary>
    public DbSet<CommentEntity> Comments => this.Set<CommentEntity>();

    /// <summary>
    /// Configures the entity relationships and seeds initial data for the database.
    /// </summary>
    /// <param name="modelBuilder">The model builder used to configure entities.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        _ = modelBuilder.Entity<TodoListEntity>().HasData(
            new TodoListEntity { Id = 1, Title = "Sample List", Description = "This is seeded data." },
            new TodoListEntity { Id = 2, Title = "Groceries", Description = "Buy milk, eggs, bread" });

        _ = modelBuilder.Entity<TaskEntity>().HasData(
                new TaskEntity
                {
                    Id = 1,
                    Title = "Finish project report",
                    Description = "Complete the final report for Q4",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.UtcNow.AddDays(2),
                    //TaskStatusId = 1,
                    TodoListId = 1,
                },
                new TaskEntity
                {
                    Id = 2,
                    Title = "Prepare meeting slides",
                    Description = "Slides for Monday meeting",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.UtcNow.AddDays(1),
                    //TaskStatusId = 1,
                    TodoListId = 1,
                },
                new TaskEntity
                {
                    Id = 3,
                    Title = "Buy groceries",
                    Description = "Milk, eggs, bread",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.UtcNow.AddDays(3),
                    //TaskStatusId = 1,
                    TodoListId = 2,
                });

        _ = modelBuilder.Entity<TaskAssignmentEntity>().HasData(
            new TaskAssignmentEntity { Id = 1, TaskId = 1, UserId = "user1" },
            new TaskAssignmentEntity { Id = 2, TaskId = 2, UserId = "user1" },
            new TaskAssignmentEntity { Id = 3, TaskId = 3, UserId = "user2" });

        // Composite key for join table
        _ = modelBuilder.Entity<TaskTagEntity>()
            .HasKey(tt => new { tt.TaskId, tt.TagId });

        // Configure relationships (optional but recommended)
        _ = modelBuilder.Entity<TaskTagEntity>()
            .HasOne(tt => tt.Tasks)
            .WithMany(t => t.TaskTags)
            .HasForeignKey(tt => tt.TaskId);

        _ = modelBuilder.Entity<TaskTagEntity>()
            .HasOne(tt => tt.Tags)
            .WithMany(t => t.TaskTags)
            .HasForeignKey(tt => tt.TagId);

        _ = modelBuilder.Entity<CommentEntity>()
            .HasKey(c => c.Id);

        _ = modelBuilder.Entity<CommentEntity>()
            .HasOne(c => c.Task)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskId);

        _ = modelBuilder.Entity<TaskTagEntity>().HasData(
        new { TaskId = 1, TagId = 1 },
        new { TaskId = 2, TagId = 2 },
        new { TaskId = 3, TagId = 2 },
        new { TaskId = 3, TagId = 1 });
    }
}
