using TeamTaskManagementSystem.Domain.Entities;
public class FeatureTaskFactory : TaskFactory
{
    public override Task CreateTask(TaskDto dto)
    {
        return new FeatureTask
        {
            Title = dto.Title,
            Description = dto.Description,
            Deadline = dto.Deadline
        };
    }
}