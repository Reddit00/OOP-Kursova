namespace TeamTaskManagementSystem.Domain.Entities
{
    public class UserTeam
    {
        public int UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public int TeamId { get; set; }
        public virtual Team Team { get; set; }
    }
}