using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Services;
using TodoListApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<TodoListDbContext>(options =>
{
    _ = options.UseSqlServer(builder.Configuration["ConnectionStrings:TodoListDb"]);
});

builder.Services.AddScoped<ITodoListService, TodoListDatabaseService>();
builder.Services.AddScoped<ITaskService, TaskDatabaseService>();
builder.Services.AddScoped<ITaskAssignmentService, TaskAssignmentDatabaseService>();
builder.Services.AddScoped<ISearchService, SearchDatabaseService>();
builder.Services.AddScoped<ITagService, TagDatabaseService>();
builder.Services.AddScoped<ICommentService, CommentDatabaseService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
