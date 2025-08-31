namespace StudentScheduleApp.Models
{
    public class TeacherInfo
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = "Не указана";
        public string Email { get; set; } = "Не указан";
    }
}