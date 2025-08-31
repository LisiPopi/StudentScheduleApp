using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "Група")]
        public int GroupId { get; set; } // связь по Id

        public string? GroupName { get; set; } // для отображения названия группы

        public int Course { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Логін")]
        public string UserName { get; set; } // <-- добавлено

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }
    }
}
