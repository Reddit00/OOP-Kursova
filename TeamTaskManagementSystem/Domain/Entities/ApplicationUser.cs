using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace TeamTaskManagementSystem.Domain.Entities
{
    public class ApplicationUser
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        public string FullName { get; set; }
        public string Role { get; set; } // Наприклад: "Admin", "Developer"
        // Навігаційні властивості
        public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
        public virtual ICollection<UserTeam> UserTeams { get; set; } = new List<UserTeam>();
    }
}