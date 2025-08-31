using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class TeacherViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть ім'я")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Вкажіть прізвище")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Вкажіть ім'я користувача")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } // необязательный для редактирования

        [Required]
        [Display(Name = "Група")]
        public int GroupId { get; set; } // связь по Id
    }
}
