using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Database.Context;
using TodoListApp.Services.Database.Services;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Tests.Helpers;
using Xunit;

namespace TodoListApp.Services.Tests.ServicesTests
{
    public class TodoListDatabaseServiceTests : IDisposable
    {
        private readonly TodoListDbContext context;
        private readonly ITodoListService service;
        private bool disposed;

        public TodoListDatabaseServiceTests()
        {
            var opt = new DbContextOptionsBuilder<TodoListDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            this.context = new TodoListDbContext(opt);
            this.service = new TodoListDatabaseService(this.context);
        }

        [Fact]
        public async Task AddAsyncSuccess()
        {
            // Arrange
            var todoList = Utils.CreateCorrectTodoListModel(1);

            // Act
            _ = await this.service.AddAsync(todoList);
            var fetched = await this.service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(fetched);
            Assert.Equal(1, fetched.Id);
            Assert.Equal(todoList.Title, fetched.Title);
            Assert.Equal(todoList.Description, fetched.Description);
            Assert.NotNull(fetched.OwnerId);
        }

        [Fact]
        public async Task GetAllAsyncSuccess()
        {
            // Arrange
            var todoList = Utils.CreateCorrectTodoListModel(1);
            _ = await this.service.AddAsync(todoList);

            // Act
            var fetched = await this.service.GetAllAsync();

            // Assert
            _ = Assert.Single(fetched);
            Assert.Equal("1", fetched.First().Title);
            Assert.Equal("1", fetched.First().Description);
            Assert.NotNull(fetched.First().OwnerId);
        }

        [Fact]
        public async Task GetByIdAsyncSuccess()
        {
            // Arrange
            var todoList = Utils.CreateCorrectTodoListModel(1);
            _ = await this.service.AddAsync(todoList);

            // Act
            var fetched = await this.service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(fetched);
            Assert.Equal("1", fetched.Title);
            Assert.Equal("1", fetched.Description);
            Assert.NotNull(fetched.OwnerId);
        }

        [Fact]
        public async Task UpdateAsync()
        {
            // Arrange
            var todoList = Utils.CreateCorrectTodoListModel(1);
            _ = await this.service.AddAsync(todoList);

            var newTodoList = Utils.CreateCorrectTodoListModel(2);
            newTodoList.Id = 1;

            // Act
            _ = this.service.UpdateAsync(newTodoList);
            var fetched = await this.service.GetByIdAsync(1);


            // Assert
            Assert.NotNull(fetched);
            Assert.Equal("2", fetched.Title);
            Assert.Equal("2", fetched.Description);
            Assert.NotNull(fetched.OwnerId);
        }

        [Fact]
        public async Task DeleteAsync()
        {

            // Arrange
            var todoList = Utils.CreateCorrectTodoListModel(1);
            _ = await this.service.AddAsync(todoList);

            // Act
            _ = this.service.DeleteAsync(1);
            var fetched = await this.service.GetByIdAsync(1);

            // Arrange
            Assert.Null(fetched);
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    this.context.Dispose();
                }

                this.disposed = true;
            }
        }
    }
}
