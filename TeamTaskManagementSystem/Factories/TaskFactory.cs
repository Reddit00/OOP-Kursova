using TeamTaskManagementSystem.Domain.Entities;
public abstract class TaskFactory
{
    public abstract Task CreateTask(TaskDto dto);
}