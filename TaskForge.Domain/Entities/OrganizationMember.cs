using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Identity.Client;
using TaskForge.Domain.Enums;

namespace TaskForge.Domain.Entities
{
    public class OrganizationMember
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, MaxLength(20)]
        public RoleEnum Role { get; set; } = RoleEnum.Member;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Organization? Organization { get; set; } = null!;
        public User? User { get; set; } = null!;
    }
}
