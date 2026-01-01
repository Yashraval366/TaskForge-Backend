using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskForge.Domain.Entities
{
    public class TaskActivity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaskItemId { get; set; }

        [Required, MaxLength(50)]
        public string ActionType { get; set; } = null!; // StatusChanged, Assigned, etc.

        [MaxLength(200)]
        public string? OldValue { get; set; }

        [MaxLength(200)]
        public string? NewValue { get; set; }

        [Required]
        public int PerformedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public TaskItem? TaskItem { get; set; } = null!;
        public User? PerformedByUser { get; set; } = null!;
    }
}
