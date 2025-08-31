using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class AppUser : IdentityUser
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string FullName => $"{FirstName} {LastName}";

        [MaxLength(50)]
        public string? GroupName { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        public virtual Student? Student { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
