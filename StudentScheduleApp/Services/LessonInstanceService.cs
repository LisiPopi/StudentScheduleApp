using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;

namespace StudentScheduleApp.Services
{
    public class LessonInstanceService
    {
        private readonly AppDbContext _context;

        public LessonInstanceService(AppDbContext context)
        {
            _context = context;
        }

        // Генерация уроков на месяц назад и месяц вперёд
        public async Task GenerateLessonInstances(int scheduleId)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == scheduleId);
            if (schedule == null) return;

            var startDate = DateTime.Today.AddMonths(-1);
            var endDate = DateTime.Today.AddMonths(1);

            var scheduleDays = schedule.Day
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(d => d.Trim())
                .ToList();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dayName = date.DayOfWeek switch
                {
                    DayOfWeek.Monday => "Понеділок",
                    DayOfWeek.Tuesday => "Вівторок",
                    DayOfWeek.Wednesday => "Середа",
                    DayOfWeek.Thursday => "Четвер",
                    DayOfWeek.Friday => "П’ятниця",
                    _ => null
                };

                if (dayName != null && scheduleDays.Contains(dayName))
                {
                    bool exists = await _context.LessonInstances
                        .AnyAsync(l => l.ScheduleId == scheduleId && l.Date == date);

                    if (!exists)
                    {
                        _context.LessonInstances.Add(new LessonInstance
                        {
                            ScheduleId = scheduleId,
                            Date = date
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
