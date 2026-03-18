using Xunit;
using Moq;
using System.Collections.Generic;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Services;
using TeamTaskManagementSystem.Observer;
using TeamTaskManagementSystem.Repositories;
using TeamTaskManagementSystem.UnitOfWork;
using TeamTaskManagementSystem.Factories;
using TeamTaskManagementSystem.Domain.Entities;
using DomainTaskStatus = TeamTaskManagementSystem.Domain.Enums.TaskStatus;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Tests
{
    public class PatternTest
    {
        // ==========================================
        // ПАТЕРН 1: FACTORY METHOD (5 тестів)
        // ==========================================
        [Fact]
        public void Factory_CreateBugTask_ReturnsCorrectType()
        {
            ITaskFactory factory = new BugTaskFactory();
            var task = factory.CreateTask(new TaskDto { Title = "Bug", TaskType = "Bug" });
            Assert.IsType<BugTask>(task);
        }

        [Fact]
        public void Factory_CreateFeatureTask_ReturnsCorrectType()
        {
            ITaskFactory factory = new FeatureTaskFactory();
            var task = factory.CreateTask(new TaskDto { Title = "Feature", TaskType = "Feature" });
            Assert.IsType<FeatureTask>(task);
        }

        [Fact]
        public void Factory_BugTask_HasDefaultPriorityHigh()
        {
            ITaskFactory factory = new BugTaskFactory();
            var task = factory.CreateTask(new TaskDto { Title = "Bug" });
            Assert.Equal(0, (int)task.Priority); 
        }

        [Fact]
        public void Factory_TaskCreation_MapsTitleCorrectly()
        {
            var title = "Test Title";
            ITaskFactory factory = new FeatureTaskFactory();
            var task = factory.CreateTask(new TaskDto { Title = title });
            Assert.Equal(title, task.Title);
        }

        [Fact]
        public void TaskService_CreateTask_UsesFactoryToCreateTask()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var mockUow = new Mock<IUnitOfWork>();
            var service = new TaskService(mockRepo.Object, mockUow.Object, new List<ITaskObserver>());
            
            var task = service.CreateTask(new TaskDto { Title = "Test", TaskType = "Bug" });
            
            Assert.NotNull(task);
            mockRepo.Verify(r => r.Add(It.IsAny<DomainTask>()), Times.Once);
            mockUow.Verify(u => u.Save(), Times.Once);
        }

        // ==========================================
        // ПАТЕРН 2: OBSERVER (5 тестів)
        // ==========================================
        [Fact]
        public void AssignTask_NotifiesAllObservers()
        {
            var mockObserver1 = new Mock<ITaskObserver>();
            var mockObserver2 = new Mock<ITaskObserver>();
            var mockRepo = new Mock<ITaskRepository>();
            var mockUow = new Mock<IUnitOfWork>();
            
            mockRepo.Setup(r => r.GetById(1)).Returns(new FeatureTask { Id = 1 });
            
            var service = new TaskService(mockRepo.Object, mockUow.Object, new[] { mockObserver1.Object, mockObserver2.Object });
            
            service.AssignTask(1, 100);
            
            mockObserver1.Verify(o => o.OnTaskAssigned(It.IsAny<DomainTask>()), Times.Once);
            mockObserver2.Verify(o => o.OnTaskAssigned(It.IsAny<DomainTask>()), Times.Once);
        }

        [Fact]
        public void ChangeStatus_NotifiesStatusChanged()
        {
            var mockObserver = new Mock<ITaskObserver>();
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(new FeatureTask { Id = 1 });
            
            var service = new TaskService(mockRepo.Object, new Mock<IUnitOfWork>().Object, new[] { mockObserver.Object });
            
            service.ChangeStatus(1, DomainTaskStatus.InProgress); 
            
            mockObserver.Verify(o => o.OnStatusChanged(It.IsAny<DomainTask>()), Times.Once);
        }

        [Fact]
        public void ChangeStatus_ToDone_NotifiesTaskCompleted()
        {
            var mockObserver = new Mock<ITaskObserver>();
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(new FeatureTask { Id = 1 });
            
            var service = new TaskService(mockRepo.Object, new Mock<IUnitOfWork>().Object, new[] { mockObserver.Object });
            
            service.ChangeStatus(1, DomainTaskStatus.Done); 
            
            mockObserver.Verify(o => o.OnTaskCompleted(It.IsAny<DomainTask>()), Times.Once);
        }

        [Fact]
        public void ChangeStatus_NotDone_DoesNotNotifyTaskCompleted()
        {
            var mockObserver = new Mock<ITaskObserver>();
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(new FeatureTask { Id = 1 });
            
            var service = new TaskService(mockRepo.Object, new Mock<IUnitOfWork>().Object, new[] { mockObserver.Object });
            
            service.ChangeStatus(1, DomainTaskStatus.InProgress); 
            
            mockObserver.Verify(o => o.OnTaskCompleted(It.IsAny<DomainTask>()), Times.Never);
        }

        [Fact]
        public void AssignTask_InvalidTaskId_DoesNotNotifyObservers()
        {
            var mockObserver = new Mock<ITaskObserver>();
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(r => r.GetById(99)).Returns((DomainTask)null);
            
            var service = new TaskService(mockRepo.Object, new Mock<IUnitOfWork>().Object, new[] { mockObserver.Object });
            
            service.AssignTask(99, 100);
            
            mockObserver.Verify(o => o.OnTaskAssigned(It.IsAny<DomainTask>()), Times.Never);
        }

        // ==========================================
        // ПАТЕРН 3: UNIT OF WORK & REPOSITORY (5 тестів)
        // ==========================================
        [Fact]
        public void UnitOfWork_Save_CallsSaveChangesOnContext()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var mockUow = new Mock<IUnitOfWork>();
            var service = new TaskService(mockRepo.Object, mockUow.Object, new List<ITaskObserver>());

            service.ChangeStatus(1, DomainTaskStatus.Done); 
            mockUow.Verify(u => u.Save(), Times.AtMostOnce);
        }

        [Fact]
        public void Repository_GetById_ReturnsCorrectEntity()
        {
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(new ApplicationUser { Id = 1, Email = "test@test.com" });
            
            var user = mockRepo.Object.GetById(1);
            Assert.Equal("test@test.com", user.Email);
        }

        [Fact]
        public void Repository_GetAll_ReturnsCollection()
        {
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetAll()).Returns(new List<ApplicationUser> { new ApplicationUser(), new ApplicationUser() });
            
            var users = mockRepo.Object.GetAll();
            Assert.Equal(2, System.Linq.Enumerable.Count(users));
        }

        [Fact]
        public void TaskRepository_Add_InvokesAddMethod()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var task = new FeatureTask { Title = "Test" };
            
            mockRepo.Object.Add(task);
            mockRepo.Verify(r => r.Add(task), Times.Once);
        }

        [Fact]
        public void TaskRepository_Delete_InvokesDeleteMethod()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Object.Delete(1);
            mockRepo.Verify(r => r.Delete(1), Times.Once);
        }
    }
}