using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TodoListApp.Services.Interfaces;
using TodoListApp.Services.Models;
using TodoListApp.WebApi.Controllers;
using TodoListApp.WebApi.Models;
using Xunit;

namespace TodoListApp.WebApi.Tests.ControllersTests
{
    public class TodoListControllerTests
    {
        private readonly Mock<ITodoListService> mock;
        private readonly Mock<ILogger<TodoListController>> mockLogger;
        private readonly TodoListController controller;

        public TodoListControllerTests()
        {
            this.mock = new Mock<ITodoListService>();
            this.mockLogger = new Mock<ILogger<TodoListController>>();
            this.controller = new TodoListController(this.mock.Object, this.mockLogger.Object);
        }

        [Fact]
        public async Task CreateReturnsCreatedAtAction()
        {
            // Arrange
            var todoList = CreateCorrectObject(1);
            var todoListCreate = CreateCorrectCreateObject(1);

            _ = this.mock.Setup(m => m.AddAsync(It.IsAny<TodoList>())).ReturnsAsync(todoList);

            // Act
            var res = await this.controller.Create(todoListCreate);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(res.Result);
            var fetched = Assert.IsType<TodoList>(createdAtActionResult.Value);
            Assert.Equal(todoList.Title, fetched.Title);
            Assert.Equal(todoList.Description, fetched.Description);
            Assert.Equal(todoList.OwnerId, fetched.OwnerId);
        }

        [Fact]
        public async Task CreateModelIsNullReturnsBadRequest()
        {
            // Act
            var res = await this.controller.Create(null);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(res.Result);
            Assert.Equal("Request body can not be null", badRequest.Value);
        }

        [Fact]
        public async Task CreateModelStateIsIncorrectReturnsBadRequest()
        {
            // Arrange
            var todoListCreate = CreateCorrectCreateObject(1);
            todoListCreate.Title = string.Empty;
            this.controller.ModelState.AddModelError("Title", "Required");

            // Act
            var res = await this.controller.Create(todoListCreate);

            // Assert
            var objectRequestResult = Assert.IsType<BadRequestObjectResult>(res.Result);
            Assert.Equal(StatusCodes.Status400BadRequest, objectRequestResult.StatusCode);
        }


        [Fact]
        public async Task GetByIdReturnsOkResult()
        {
            // Arrange
            var todoList = CreateCorrectObject(1);

            _ = this.mock.Setup(m => m.GetByIdAsync(1)).ReturnsAsync(todoList);

            // Act
            var res = await this.controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(res.Result);
            var fetched = Assert.IsType<TodoListModel>(okResult.Value);
            Assert.Equal(todoList.Title, fetched.Title);
            Assert.Equal(todoList.Description, fetched.Description);
            Assert.Equal(todoList.OwnerId, fetched.OwnerId);
        }

        [Fact]
        public async Task GetAllReturnsOkResult()
        {
            // Arrange
            var todoList = CreateCorrectObject(1);

            _ = this.mock.Setup(m => m.GetAllAsync()).ReturnsAsync(new List<TodoList> { todoList });

            // Act
            var res = await this.controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(res.Result);
            var fetched = Assert.IsAssignableFrom<IEnumerable<TodoListModel>>(okResult.Value);
            _ = Assert.Single(fetched);
            Assert.Equal(todoList.Title, fetched.First().Title);
            Assert.Equal(todoList.Description, fetched.First().Description);
            Assert.Equal(todoList.OwnerId, fetched.First().OwnerId);
        }

        [Fact]
        public async Task UpdateReturnsNoContent()
        {
            // Arrange
            var todoListCreateModel = CreateCorrectModel(1);

            _ = this.mock.Setup(s => s.UpdateAsync(It.IsAny<TodoList>())).ReturnsAsync(true);

            // Act
            var res = await this.controller.UpdateAsync(1, todoListCreateModel);

            _ = Assert.IsType<NoContentResult>(res);
        }

        [Fact]
        public async Task DeleteReturnsNoContent()
        {
            _ = this.mock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var res = await this.controller.Delete(1);

            _ = Assert.IsType<NoContentResult>(res);
        }

        public static TodoListModel CreateCorrectModel(int id)
        {
            return new TodoListModel { Id = id, Title = $"{id}", Description = $"{id}", StartDate = DateTime.Now, OwnerId = $"{id}" };
        }

        public static TodoList CreateCorrectObject(int id)
        {
            return new TodoList { Id = id, Title = $"{id}", Description = $"{id}", StartDate = DateTime.Now, OwnerId = $"{id}" };
        }

        public static TodoListCreateModel CreateCorrectCreateObject(int id)
        {
            return new TodoListCreateModel { Title = $"{id}", Description = $"{id}", OwnerId = $"{id}" };
        }
    }
}
