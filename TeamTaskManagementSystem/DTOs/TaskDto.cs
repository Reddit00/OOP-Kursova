using TeamTaskManagementSystem.Domain.Enums;
public class TaskDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Deadline { get; set; }
    public PriorityLevel Priority { get; set; }
    public string Type { get; set; }
}