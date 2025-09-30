using TodoListApp.Services.Interfaces;
using TodoListApp.Services.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<ITodoListWebApiService, TodoListWebApiService>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://localhost:5001/");
});

builder.Services.AddHttpClient<ITaskWebApiService, TaskWebApiService>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://localhost:5001/");
});

builder.Services.AddHttpClient<ITaskAssignmentWebApiService, TaskAssignmentWebApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
});

builder.Services.AddHttpClient<ISearchWebApiService, SearchWebApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Home/Error");

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    _ = app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
