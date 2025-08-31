using StudentScheduleApp.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public int GroupId { get; set; }   // 🔹 внешний ключ
    public Group Group { get; set; }  // 🔹 навигация

    public int Course { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    public ICollection<Grades> Grades { get; set; } = new List<Grades>();
    public ICollection<Absence> Absences { get; set; } = new List<Absence>();
}
}
