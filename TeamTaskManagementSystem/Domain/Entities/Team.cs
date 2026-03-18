using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace TeamTaskManagementSystem.Domain.Entities
{
    public class Team
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public virtual ICollection<UserTeam> UserTeams { get; set; } = new List<UserTeam>();
    }
}