using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Entities;

namespace TodoListApp.Services.Database.Context;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists => this.Set<TodoListEntity>();

    public DbSet<TaskEntity> Tasks => this.Set<TaskEntity>();

    public DbSet<TaskAssignmentEntity> TaskAssignments => this.Set<TaskAssignmentEntity>();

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
    }
}
