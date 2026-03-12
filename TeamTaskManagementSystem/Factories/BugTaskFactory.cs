using TeamTaskManagementSystem.Domain.Entities;
public class BugTaskFactory : TaskFactory
{
    public override Task CreateTask(TaskDto dto)
    {
        return new BugTask
        {
            Title = dto.Title,
            Description = dto.Description,
            Deadline = dto.Deadline
        };
    }
}