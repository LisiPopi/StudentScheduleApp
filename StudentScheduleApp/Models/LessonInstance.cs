using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class LessonInstance
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        [Required]
        [Display(Name = "Дата")]
        public DateTime Date { get; set; }

        [Display(Name = "Скасовано")]
        public bool IsCancelled { get; set; } = false;

        [Display(Name = "Примітки")]
        public string? Notes { get; set; }

        [Display(Name = "Тип заняття")]
        public LessonType LessonType { get; set; } = LessonType.Лекція;

        // Навигация
        public virtual Schedule Schedule { get; set; } = null!;
        public virtual ICollection<Grades> Grades { get; set; } = new List<Grades>();
    }
}