using System;
using System.Collections.Generic;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Factories;
using TeamTaskManagementSystem.Observer;
using TeamTaskManagementSystem.Repositories;
using TeamTaskManagementSystem.UnitOfWork;

// Важливі аліаси для уникнення конфліктів із системними Task
using TaskStatus = TeamTaskManagementSystem.Domain.Enums.TaskStatus;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _taskRepo;
        private readonly IUnitOfWork _uow;
        private readonly IEnumerable<ITaskObserver> _observers;

        public TaskService(ITaskRepository taskRepo, IUnitOfWork uow, IEnumerable<ITaskObserver> observers)
        {
            _taskRepo = taskRepo;
            _uow = uow;
            _observers = observers;
        }
        // Метод для бота (отримати всі задачі)
        public IEnumerable<DomainTask> GetAll()
        {
            return _taskRepo.GetAll();
        }

        // Метод для контролера (отримати задачу по ID)
        public DomainTask GetById(int id)
        {
            return _taskRepo.GetById(id);
        }
        public DomainTask CreateTask(TaskDto dto)
        {
            // Використовуємо патерн Factory для створення потрібного типу задачі
            ITaskFactory factory = dto.TaskType?.ToLower() == "bug" 
                ? new BugTaskFactory() 
                : new FeatureTaskFactory();

            var task = factory.CreateTask(dto);
            
            _taskRepo.Add(task);
            _uow.Save(); // Зберігаємо через Unit of Work

            return task;
        }

        public void AssignTask(int taskId, int userId)
        {
            var task = _taskRepo.GetById(taskId);
            if (task != null)
            {
                task.AssignedToId = userId;
                _taskRepo.Update(task);
                _uow.Save();
                
                // Сповіщаємо підписників (Observer Pattern)
                foreach (var observer in _observers)
                {
                    observer.OnTaskAssigned(task);
                }
            }
        }

        public void ChangeStatus(int taskId, TaskStatus status)
        {
            var task = _taskRepo.GetById(taskId);
            if (task != null)
            {
                task.Status = status;
                _taskRepo.Update(task);
                _uow.Save();

                // Сповіщаємо про зміну статусу
                foreach (var observer in _observers)
                {
                    observer.OnStatusChanged(task);
                    
                    // Якщо задачу завершено, викликаємо додаткову подію
                    if (status == TaskStatus.Done)
                    {
                        observer.OnTaskCompleted(task);
                    }
                }
            }
        }

        public void CreateSimpleTask(string text)
        {
            // Найпростіша реалізація для Telegram бота
            var dto = new TaskDto 
            { 
                Title = text, 
                TaskType = "Feature",
                Description = "Створено через Telegram",
                Deadline = DateTime.UtcNow.AddDays(7)
            };
            
            CreateTask(dto);
        }
    }
}