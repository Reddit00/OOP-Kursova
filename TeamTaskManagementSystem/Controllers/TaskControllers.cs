using Microsoft.AspNetCore.Mvc;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Domain.Enums;
using TeamTaskManagementSystem.Services;
namespace TeamTaskManagementSystem.Controllers;
[ApiController]
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly TaskService _service;
    public TaskController(TaskService service)
    {
        _service = service;
    }
    [HttpPost]
    public async Task<IActionResult> Create(TaskDto dto)
    {
        var task = await _service.CreateFromDto(dto);
        return Ok(task);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetTasks());
    }
    [HttpPut("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, TaskStatus status)
    {
        await _service.ChangeStatus(id, status);
        return Ok();
    }
    [HttpGet("kanban")]
    public async Task<IActionResult> Kanban()
    {
        var tasks = await _service.GetTasks();
        return Ok(new
        {
            todo = tasks.Where(t => t.Status == TaskStatus.New),
            progress = tasks.Where(t => t.Status == TaskStatus.InProgress),
            done = tasks.Where(t => t.Status == TaskStatus.Done)
        });
    }
}