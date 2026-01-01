using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Domain.Enums;

namespace TaskForge.Domain.Entities
{
    public class ProjectMember
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; } = "Contributor";
        // Manager, Contributor

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Project? Project { get; set; } = null!;
        public User? User { get; set; } = null!;
    }
}
