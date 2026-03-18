using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TeamTaskManagementSystem.Domain.Enums;
using DomainTaskStatus = TeamTaskManagementSystem.Domain.Enums.TaskStatus;
namespace TeamTaskManagementSystem.Domain.Entities
{
    public abstract class Task : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public DomainTaskStatus Status { get; set; } = DomainTaskStatus.New;
        public PriorityLevel Priority { get; set; }
        // Зв'язок з користувачем (AssignedTo)
        public int? AssignedToId { get; set; }
        [ForeignKey("AssignedToId")]
        public virtual ApplicationUser AssignedTo { get; set; }
    }
}