using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.Domain.Enums;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Factories;
using TeamTaskManagementSystem.Observers;
namespace TeamTaskManagementSystem.Services;
public class TaskService
{
    private readonly IUnitOfWork _uow;
    private readonly IEnumerable<ITaskObserver> _observers;
    public TaskService(IUnitOfWork uow, IEnumerable<ITaskObserver> observers)
    {
        _uow = uow;
        _observers = observers;
    }
    public async Task<List<Task>> GetTasks()
    {
        return await _uow.Tasks.GetAll();
    }
    public async Task<Task> CreateFromDto(TaskDto dto)
    {
        TaskFactory factory;
        if (dto.Type == "bug")
            factory = new BugTaskFactory();
        else
            factory = new FeatureTaskFactory();
        var task = factory.CreateTask(dto);
        await _uow.Tasks.Add(task);
        await _uow.Save();
        foreach (var o in _observers)
            o.OnTaskAssigned(task);
        return task;
    }
    public async Task ChangeStatus(int id, TaskStatus status)
    {
        var task = await _uow.Tasks.GetById(id);
        task.Status = status;
        await _uow.Save();
        foreach (var o in _observers)
            o.OnStatusChanged(task);
        if (status == TaskStatus.Done)
            foreach (var o in _observers)
                o.OnTaskCompleted(task);
    }
}