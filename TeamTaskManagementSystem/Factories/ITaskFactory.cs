using TeamTaskManagementSystem.DTOs;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;
namespace TeamTaskManagementSystem.Factories
{
    public interface ITaskFactory
    {
        DomainTask CreateTask(TaskDto dto);
    }
}