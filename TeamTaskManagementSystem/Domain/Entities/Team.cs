namespace TeamTaskManagementSystem.Domain.Entities;
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<UserTeam> UserTeams { get; set; } = new();
}