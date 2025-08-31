namespace StudentScheduleApp.Models
{
    public class GradeJournalViewModel
    {
        public List<Student> Students { get; set; } = new();
        public List<Grades> Grades { get; set; } = new();
    }

}
