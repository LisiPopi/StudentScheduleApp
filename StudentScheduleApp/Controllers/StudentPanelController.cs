using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;
using StudentScheduleApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace StudentScheduleApp.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentPanelController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly LessonInstanceService _lessonService;

        public StudentPanelController(AppDbContext context, UserManager<AppUser> userManager, LessonInstanceService lessonService)
        {
            _context = context;
            _userManager = userManager;
            _lessonService = lessonService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users
                .Include(u => u.Student)
                .ThenInclude(s => s.Grades)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null || user.Student == null)
                return NotFound("Студент не знайдений");

            ViewBag.StudentName = user.FullName;
            ViewBag.GroupName = user.Student.Group?.Name ?? "Не вказано";
            ViewBag.GradesCount = user.Student.Grades?.Count ?? 0;
            ViewBag.AverageGrade = user.Student.Grades?.Any() == true
                ? user.Student.Grades.Average(g => g.Score).ToString("F1")
                : "Немає оцінок";

            return View();
        }

        public async Task<IActionResult> Schedule(int weekOffset = 0)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users
                .Include(u => u.Student)
                .ThenInclude(s => s.Group)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user?.Student == null)
                return NotFound("Студента не знайдено");

            var studentSchedules = await _context.Schedules
                .Where(s => s.GroupId == user.Student.GroupId)
                .ToListAsync();

            foreach (var sched in studentSchedules)
                await _lessonService.GenerateLessonInstances(sched.Id);

            // Определяем текущую неделю с учётом weekOffset
            var today = DateTime.Today.AddDays(weekOffset * 7);
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1); // понедельник
            var endOfWeek = startOfWeek.AddDays(6); // воскресенье

            var lessons = await _context.LessonInstances
                .Where(li => li.Schedule.GroupId == user.Student.GroupId
                             && li.Date >= startOfWeek
                             && li.Date <= endOfWeek)
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Teacher)
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Classroom)
                .OrderBy(li => li.Date)
                .ThenBy(li => li.Schedule.StartTime)
                .ToListAsync();

            ViewBag.StartOfWeek = startOfWeek.ToString("dd.MM.yyyy");
            ViewBag.EndOfWeek = endOfWeek.ToString("dd.MM.yyyy");
            ViewBag.WeekOffset = weekOffset;
            ViewBag.GroupName = user.Student.Group?.Name ?? "Не вказано";

            return View(lessons);
        }


        // 📘 Мої оцінки
        public async Task<IActionResult> Grades()
        {
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // это GUID
            var student = await _context.Students
                .Include(s => s.Grades)
                    .ThenInclude(g => g.LessonInstance)
                        .ThenInclude(li => li.Schedule)
                            .ThenInclude(sch => sch.Subject)
                .FirstOrDefaultAsync(s => s.AppUserId == appUserId);

            if (student == null)
                return NotFound();

            return View(student.Grades.ToList());
        }

        // 🚫 Пропуски
        public async Task<IActionResult> Absences()
        {
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _context.Students
                .Include(s => s.Absences)
                    .ThenInclude(a => a.Schedule)
                        .ThenInclude(sch => sch.Subject)
                .FirstOrDefaultAsync(s => s.AppUserId == appUserId);

            if (student == null)
                return NotFound();

            return View(student.Absences.ToList());
        }

        public async Task<IActionResult> LessonDetails(int lessonInstanceId)
        {
            var lesson = await _context.LessonInstances
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Teacher)
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Classroom)
                .FirstOrDefaultAsync(li => li.Id == lessonInstanceId);

            if (lesson == null)
                return NotFound();

            return PartialView("_LessonDetailsPartial", lesson);
        }
    }
}
