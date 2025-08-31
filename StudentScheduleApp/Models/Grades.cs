using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Grades
    {
        public int Id { get; set; }

        [Required]
        public int LessonInstanceId { get; set; }   // внешний ключ

        [Required]
        public int StudentId { get; set; }

        [Required]
        [Range(1, 12)] // в Украине 1–12, можно поменять на 1–5
        public int Score { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public int ScheduleId { get; set; }

        // 🔹 Навигация
        public virtual LessonInstance LessonInstance { get; set; } = null!;
        public virtual Student Student { get; set; } = null!;

        // Удобные свойства
        public string SubjectName => LessonInstance?.Schedule?.Subject?.Name ?? "Невідомо";
        public DateTime LessonDate => LessonInstance?.Date ?? DateTime.MinValue;
    }
}
