using System.ComponentModel.DataAnnotations;

namespace StudentScheduleApp.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        // Зв’язок з Group
        [Required]
        [Display(Name = "Група")]
        public int GroupId { get; set; }   // foreign key

        public Group? Group { get; set; }  // навігаційна властивість
        public string GroupName => Group?.Name ?? "Не вказано";

        [Required]
        [Display(Name = "День тижня")]
        public string Day { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Час початку")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Display(Name = "Час закінчення")]
        public TimeSpan EndTime { get; set; }

        public string Time => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";

        // Предмет
        [Required]
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public string SubjectName => Subject?.Name ?? "Не вказано";

        // Викладач
        [Required]
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public string TeacherFullName => Teacher?.FullName ?? "Не вказано";

        // Аудиторія
        [Required]
        public int ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }
        public string ClassroomInfo => Classroom != null ? $"{Classroom.Name} ({Classroom.Building}-{Classroom.Floor})" : "Не вказано";

        // Оцінки і відвідуваність
        public virtual ICollection<Grades> Grades { get; set; } = new List<Grades>();
        public virtual ICollection<Absence> Absences { get; set; } = new List<Absence>();
        public ICollection<LessonInstance> LessonInstances { get; set; } = new List<LessonInstance>();


        [Required]
        [Display(Name = "Тип заняття")]
        public LessonType LessonType { get; set; } = LessonType.Лекція;

        public string? Notes { get; set; }

        [Display(Name = "Скасовано")]
        public bool IsCancelled { get; set; } = false;

        [Display(Name = "Колір")]
        public string Color
        {
            get
            {
                if (IsCancelled) return "#808080"; // сірий
                return LessonType switch
                {
                    LessonType.Лекція => "#FF8C00",   // DarkOrange
                    LessonType.Практика => "#FF7F50", // Coral
                    LessonType.Лабораторна => "#00CED1", // DarkTurquoise
                    LessonType.Контрольна => "#FFD700", // Gold
                    _ => "#6c757d"
                };
            }
        }

        public string DisplayName
        {
            get
            {
                var name = $"{SubjectName} — {LessonType}";
                if (IsCancelled) name += " (СКАСОВАНО)";
                return name;
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum LessonType
    {
        Лекція,
        Практика,
        Лабораторна,
        Контрольна
    }
}
