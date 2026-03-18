using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Domain.Enums;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Factories
{
    public class BugTaskFactory : ITaskFactory
    {
        public DomainTask CreateTask(TaskDto dto)
        {
            return new BugTask
            {
                Title = dto.Title,
                Description = dto.Description ?? string.Empty, // Запобігаємо null
                Deadline = dto.Deadline,
                Priority = (PriorityLevel)dto.Priority, // Явне перетворення int в Enum
                AssignedToId = dto.AssignedToId,
                Severity = dto.Severity ?? "Medium"
            };
        }
    }
}