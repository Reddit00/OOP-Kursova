namespace TeamTaskManagementSystem.Domain.Entities;
public class UserTeam
{
    public int UserId { get; set; }
    public ApplicationUser User { get; set; }
    public int TeamId { get; set; }
    public Team Team { get; set; }
}