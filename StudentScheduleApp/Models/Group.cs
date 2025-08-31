using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // Студенты этой группы
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}