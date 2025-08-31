using StudentScheduleApp.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Absence
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int ScheduleId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    // Новый: отмечаем, пришёл ли студент, и если опоздал, сколько минут
    public bool IsAbsent { get; set; } = false;
    public int? LateMinutes { get; set; }

    // Новый: извинен ли пропуск
    public bool IsExcused { get; set; } = false;

    // Navigation
    public virtual Student Student { get; set; } = null!;
    public virtual Schedule Schedule { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}