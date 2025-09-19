using Microsoft.EntityFrameworkCore;

namespace TodoListApp.Services.Database.Context;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
        : base(options)
    {
    }
}
