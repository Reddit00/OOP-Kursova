using System;
using System.ComponentModel.DataAnnotations;
namespace TeamTaskManagementSystem.Domain.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}