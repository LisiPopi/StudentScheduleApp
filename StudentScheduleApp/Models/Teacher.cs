using StudentScheduleApp.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Teacher
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty; // Новое поле

    // 🔑 связь с Identity-пользователем
    public string? AppUserId { get; set; }
    public virtual AppUser? AppUser { get; set; }

    // Навигация
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    // Вычисляемое свойство
    public string FullName => $"{FirstName} {LastName}";

    // Только для ввода пароля в формах, в БД не сохраняется
    [DataType(DataType.Password)]
    public string? Password { get; set; }
    }
}
