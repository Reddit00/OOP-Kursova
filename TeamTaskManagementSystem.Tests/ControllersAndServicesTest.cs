using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using TeamTaskManagementSystem.Controllers;
using TeamTaskManagementSystem.Services;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Repositories;
using TeamTaskManagementSystem.Domain.Entities;
using System.Collections.Generic;

namespace TeamTaskManagementSystem.Tests
{
    public class ControllersAndServicesTests
    {
        // ==========================================
        // КОНТРОЛЕРИ ТА СЕРВІСИ (10 тестів)
        // ==========================================
        
        // --- TaskController Tests ---
        [Fact]
        public void TaskController_GetAllTasks_ReturnsOkResult()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(new List<Domain.Entities.Task>());
            var controller = new TaskController(null, mockRepo.Object);

            var result = controller.GetAllTasks();

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public void TaskController_CreateTask_NullTitle_ReturnsBadRequest()
        {
            var controller = new TaskController(null, null);
            var result = controller.Create(new TaskDto { Title = "" }); // Порожня назва

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void TaskController_UpdateStatus_NonExistingTask_ReturnsNotFound()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns((Domain.Entities.Task)null);
            var controller = new TaskController(null, mockRepo.Object);

            var result = controller.UpdateStatus(1, 2);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void TaskController_UpdateStatus_ExistingTask_ReturnsOk()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var mockService = new Mock<TaskService>(mockRepo.Object, new Mock<TeamTaskManagementSystem.UnitOfWork.IUnitOfWork>().Object, new List<TeamTaskManagementSystem.Observer.ITaskObserver>());
            
            mockRepo.Setup(r => r.GetById(1)).Returns(new FeatureTask { Id = 1 });
            var controller = new TaskController(mockService.Object, mockRepo.Object);

            var result = controller.UpdateStatus(1, 2);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void TaskController_AssignTask_ReturnsOk()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var mockService = new Mock<TaskService>(mockRepo.Object, new Mock<TeamTaskManagementSystem.UnitOfWork.IUnitOfWork>().Object, new List<TeamTaskManagementSystem.Observer.ITaskObserver>());
            var controller = new TaskController(mockService.Object, mockRepo.Object);

            var result = controller.AssignTask(1, 100);

            Assert.IsType<OkObjectResult>(result);
        }

        // --- UserService Tests ---
        [Fact]
        public void UserService_GetUserByEmail_ExistingEmail_ReturnsUser()
        {
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(new List<ApplicationUser> { new ApplicationUser { Email = "test@mail.com" } });
            var service = new UserService(mockRepo.Object);

            var user = service.GetUserByEmail("test@mail.com");

            Assert.NotNull(user);
            Assert.Equal("test@mail.com", user.Email);
        }

        [Fact]
        public void UserService_GetUserByEmail_NonExistingEmail_ReturnsNull()
        {
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(new List<ApplicationUser>());
            var service = new UserService(mockRepo.Object);

            var user = service.GetUserByEmail("notfound@mail.com");

            Assert.Null(user);
        }

        // --- AuthController Tests ---
        [Fact]
        public void AuthController_Register_NullDto_ReturnsBadRequest()
        {
            var controller = new AuthController(null, null);
            var result = controller.Register(null);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void AuthController_Login_NullDto_ReturnsBadRequest()
        {
            var controller = new AuthController(null, null);
            var result = controller.Login(null);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public void AuthController_GetUserInfo_NonExistingEmail_ReturnsNotFound()
        {
            var mockUserService = new Mock<UserService>(new Mock<IUserRepository>().Object);
            // Імітуємо ситуацію, коли користувача не знайдено
            var controller = new AuthController(null, new UserService(new Mock<IUserRepository>().Object));

            var result = controller.GetUserInfo("fake@mail.com");

            Assert.IsType<NotFoundResult>(result);
        }
    }
}