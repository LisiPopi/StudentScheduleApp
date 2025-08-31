using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Classroom
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Building { get; set; } = string.Empty;

        [Required]
        public int Floor { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Capacity { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Equipment { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}