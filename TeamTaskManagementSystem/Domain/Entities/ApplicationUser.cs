namespace TeamTaskManagementSystem.Domain.Entities;
public class ApplicationUser : BaseEntity
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string Role { get; set; }

    public List<Task> Tasks { get; set; }
}