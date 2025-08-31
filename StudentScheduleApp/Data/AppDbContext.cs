using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Models;

namespace StudentScheduleApp.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Grades> Grades { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<LessonInstance> LessonInstances { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Student>()
                .HasOne(s => s.AppUser)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Teacher>()
                .HasOne(t => t.AppUser)
                .WithOne(u => u.Teacher)
                .HasForeignKey<Teacher>(t => t.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Classroom-Schedule relationship
            builder.Entity<Classroom>()
                .HasMany(c => c.Schedules)
                .WithOne(s => s.Classroom)
                .HasForeignKey(s => s.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Schedule-Subject relationship
            builder.Entity<Schedule>()
                .HasOne(s => s.Subject)
                .WithMany(s => s.Schedules)
                .HasForeignKey(s => s.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Schedule-Teacher relationship
            builder.Entity<Schedule>()
                .HasOne(s => s.Teacher)
                .WithMany(t => t.Schedules)
                .HasForeignKey(s => s.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Grades relationships
            builder.Entity<Grades>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Absence relationships
            builder.Entity<Absence>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Absences)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Absence>()
                .HasOne(a => a.Schedule)
                .WithMany(s => s.Absences)
                .HasForeignKey(a => a.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            // LessonInstance - Schedule
            builder.Entity<LessonInstance>()
                .HasOne(li => li.Schedule)
                .WithMany(s => s.LessonInstances)
                .HasForeignKey(li => li.ScheduleId)
                .OnDelete(DeleteBehavior.Cascade);

            // LessonInstance - Grades
            builder.Entity<Grades>()
                .HasOne(g => g.LessonInstance)
                .WithMany(li => li.Grades)
                .HasForeignKey(g => g.LessonInstanceId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}