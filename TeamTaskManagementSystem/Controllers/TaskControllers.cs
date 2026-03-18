using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Repositories;
using TeamTaskManagementSystem.Services;
using TeamTaskManagementSystem.Domain.Enums;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _taskService;
        private readonly ITaskRepository _taskRepo;

        public TaskController(TaskService taskService, ITaskRepository taskRepo)
        {
            _taskService = taskService;
            _taskRepo = taskRepo;
        }

        // ОТРИМАТИ ВСІ ЗАДАЧІ (для дошки)
        [HttpGet]
        public ActionResult<List<DomainTask>> GetAllTasks()
        {
            return Ok(_taskRepo.GetAll());
        }

        // СТВОРИТИ ЗАДАЧУ (викликається кнопкою "Опублікувати")
        [HttpPost]
        public IActionResult Create([FromBody] TaskDto dto)
        {
            if (dto == null) return BadRequest("Дані не отримано");
            if (string.IsNullOrEmpty(dto.Title)) return BadRequest("Назва обов'язкова");

            try 
            {
                // Встановлюємо значення за замовчуванням, якщо вони порожні
                dto.TaskType ??= "Feature";
                
                var task = _taskService.CreateTask(dto);
                return Ok(task);
            }
            catch (Exception ex)
            {
                // ДИВІТЬСЯ СЮДИ: термінал напише точну причину помилки
                Console.WriteLine($"!!! ПОМИЛКА: {ex.Message}");
                if (ex.InnerException != null) Console.WriteLine($"!!! ДЕТАЛІ: {ex.InnerException.Message}");
                
                return StatusCode(500, ex.Message);
            }
        }

        // ОНОВИТИ СТАТУС (для Drag-and-Drop)
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] int newStatus)
        {
            try
            {
                // Перевіряємо чи існує задача через репозиторій безпосередньо
                var task = _taskRepo.GetById(id);
                if (task == null) return NotFound();

                _taskService.ChangeStatus(id, (TeamTaskManagementSystem.Domain.Enums.TaskStatus)newStatus);
                return Ok(new { message = "Статус оновлено" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ПРИЗНАЧИТИ ВИКОНАВЦЯ
        [HttpPut("{id}/assign")]
        public IActionResult AssignTask(int id, [FromBody] int userId)
        {
            _taskService.AssignTask(id, userId);
            return Ok(new { message = "Задачу призначено" });
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try 
            {
        // Перевіряємо, чи є така задача
        var task = _taskRepo.GetById(id);
        if (task == null) return NotFound();

        _taskRepo.Delete(id); // Переконайтеся, що в репозиторії є метод Delete
             return Ok(new { message = "Задачу видалено" });
            }
            catch (Exception ex)
            {
              return BadRequest(ex.Message);
            }
        }
    }
}