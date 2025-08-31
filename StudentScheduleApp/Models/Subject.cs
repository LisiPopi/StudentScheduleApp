using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Назва предмету")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        // Навігація
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
