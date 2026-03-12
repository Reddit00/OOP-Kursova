using TeamTaskManagementSystem.Domain.Enums;
namespace TeamTaskManagementSystem.Domain.Entities;
public abstract class Task : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatus Status { get; set; }
    public PriorityLevel Priority { get; set; }
    public int AssignedToId { get; set; }
    public ApplicationUser AssignedUser { get; set; }
}