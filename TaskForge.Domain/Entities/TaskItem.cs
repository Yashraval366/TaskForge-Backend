using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Domain.Enums;

namespace TaskForge.Domain.Entities
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        public StatusEnum Status { get; set; } = StatusEnum.ToDo; // ToDo, InProgress, Done

        [Required]
        public PriorityEnum Priority { get; set; } = PriorityEnum.Medium; // Low, Medium, High

        public int? AssignedUserId { get; set; }

        [Required]
        public int CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        // Navigation
        public Project Project { get; set; } = null!;
        public User? AssignedUser { get; set; }
        public User CreatedByUser { get; set; } = null!;
        public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
        public ICollection<TaskActivity> Activities { get; set; } = new List<TaskActivity>();
    }
}
