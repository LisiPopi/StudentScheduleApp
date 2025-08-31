using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;

namespace StudentScheduleApp.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherPanelController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TeacherPanelController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // -----------------------------
        // Головна панель
        // -----------------------------
        public IActionResult Dashboard()
        {
            return RedirectToAction("Index", "Home");
        }

        // -----------------------------
        // Групи
        // -----------------------------
        public async Task<IActionResult> ManageGroups()
        {
            var groups = await _context.Groups
                .Select(g => g.Name)
                .ToListAsync();

            return View(groups);
        }

        // -----------------------------
        // Студенти певної групи
        // -----------------------------
        public async Task<IActionResult> ManageStudents(string group)
        {
            if (string.IsNullOrEmpty(group))
                return RedirectToAction("ManageGroups");

            var groupEntity = await _context.Groups
                .FirstOrDefaultAsync(g => g.Name == group);

            if (groupEntity == null)
                return RedirectToAction("ManageGroups");

            var students = await _context.Students
                .Where(s => s.GroupId == groupEntity.Id)
                .ToListAsync();

            ViewBag.SelectedGroup = group;
            return View(students);
        }

        // -----------------------------
        // Розклад (базове)
        // -----------------------------
        public async Task<IActionResult> EditSchedule()
        {
            var appUser = await _userManager.GetUserAsync(User);
            if (appUser == null) return Unauthorized();

            var teacherEntity = await _context.Teachers
                .FirstOrDefaultAsync(t => t.AppUserId == appUser.Id);

            if (teacherEntity == null) return Unauthorized();

            var schedule = await _context.Schedules
                .Include(s => s.Classroom)
                .Include(s => s.Subject)
                .Include(s => s.Teacher)
                .Include(s => s.Group)
                .Where(s => s.TeacherId == teacherEntity.Id)
                .ToListAsync();

            ViewBag.TeacherName = $"{appUser.FirstName} {appUser.LastName}";

            return View(schedule);
        }

        // -----------------------------
        // Генерация уроков на прошлый, текущий и следующий месяц
        // -----------------------------
        // Генерация уроков на месяц назад и месяц вперёд
        private async Task GenerateLessonInstancesForSchedule(int scheduleId)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == scheduleId);
            if (schedule == null) return;

            var today = DateTime.Today;
            var startDate = today.AddMonths(-1); // месяц назад
            var endDate = today.AddMonths(1);    // месяц вперёд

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

                if (dayName != null && schedule.Day.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(d => d.Trim()).Contains(dayName))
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


        public async Task<IActionResult> LessonInstances(int scheduleId, DateTime? week)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Subject)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == scheduleId);

            if (schedule == null) return NotFound();

            // Разбиваем дни расписания на список
            var scheduleDays = schedule.Day
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(d => d.Trim())
                .ToList();

            var referenceDate = week ?? DateTime.Today;

            var startOfWeek = referenceDate.AddDays(-(int)referenceDate.DayOfWeek + 1);
            var endOfWeek = startOfWeek.AddDays(6);

            // Генерация уроков на неделю только по дням расписания
            for (var date = startOfWeek; date <= endOfWeek; date = date.AddDays(1))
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

            // Берем только уроки за неделю
            var lessons = await _context.LessonInstances
                .Where(l => l.ScheduleId == scheduleId && l.Date >= startOfWeek && l.Date <= endOfWeek)
                .Include(l => l.Grades)        // Grades теперь без ScheduleId
                .ThenInclude(g => g.Student)   // чтобы показывать информацию о студенте
                .OrderBy(l => l.Date)
                .ToListAsync();

            ViewBag.Schedule = schedule;
            ViewBag.StartOfWeek = startOfWeek;
            ViewBag.EndOfWeek = endOfWeek;
            ViewBag.PreviousWeek = startOfWeek.AddDays(-7);
            ViewBag.NextWeek = startOfWeek.AddDays(7);

            return View(lessons);
        }




        // -----------------------------
        // Форма выставления оценок
        [HttpGet]
        public async Task<IActionResult> CreateGrade(int lessonInstanceId)
        {
            var lesson = await _context.LessonInstances
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.Group)
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.Subject)
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.Teacher)
                .FirstOrDefaultAsync(l => l.Id == lessonInstanceId);

            if (lesson == null) return NotFound();

            var students = await _context.Students
                .Where(s => s.GroupId == lesson.Schedule.GroupId)
                .ToListAsync();

            // Передаем LessonInstance через ViewBag
            ViewBag.Lesson = lesson;

            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGrade(int lessonInstanceId, int[] studentIds, int?[] scores, string[] comments)
        {
            var lesson = await _context.LessonInstances
                .Include(l => l.Schedule)
                .FirstOrDefaultAsync(l => l.Id == lessonInstanceId);

            if (lesson == null) return NotFound();

            for (int i = 0; i < studentIds.Length; i++)
            {
                int studentId = studentIds[i];
                int? score = i < scores.Length ? scores[i] : null;
                string? comment = i < comments.Length ? comments[i] : null;

                // если оценки нет — пропускаем
                if (!score.HasValue) continue;

                // проверка диапазона
                if (score.Value < 1 || score.Value > 12) continue;

                var grade = new Grades
                {
                    LessonInstanceId = lessonInstanceId,
                    StudentId = studentId,
                    Score = score.Value,
                    Comment = string.IsNullOrWhiteSpace(comment) ? null : comment,
                    CreatedAt = DateTime.UtcNow,
                    ScheduleId = lesson.ScheduleId // теперь не null
                };

                _context.Grades.Add(grade);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("LessonInstances", new { scheduleId = lesson.Schedule.Id });
        }


        // GET: показать форму пропусков
        public async Task<IActionResult> ManageAbsences(int scheduleId, DateTime date)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == scheduleId);
            if (schedule == null) return NotFound();

            var students = await _context.Students
                .Where(s => s.GroupId == schedule.GroupId)
                .ToListAsync();

            // Берем существующие пропуски на эту дату
            var absences = await _context.Absences
                .Where(a => a.ScheduleId == scheduleId && a.Date == date)
                .ToListAsync();

            ViewBag.Schedule = schedule;
            ViewBag.Date = date;
            ViewBag.Absences = absences;

            return View(students);
        }

        // POST: сохранить пропуски
        [HttpPost]
        public async Task<IActionResult> ManageAbsences(
    int scheduleId,
    DateTime date,
    int[] studentIds,
    bool[] isAbsent,
    int?[] lateMinutes,
    string[] reasons,
    bool[] isExcused)
        {
            for (int i = 0; i < studentIds.Length; i++)
            {
                int studentId = studentIds[i];
                bool absent = isAbsent?.ElementAtOrDefault(i) ?? false;
                int? late = lateMinutes?.ElementAtOrDefault(i);
                string reason = reasons?.ElementAtOrDefault(i) ?? null;
                bool excused = isExcused?.ElementAtOrDefault(i) ?? false;

                var existingAbsence = await _context.Absences
                    .FirstOrDefaultAsync(a => a.StudentId == studentId && a.ScheduleId == scheduleId && a.Date == date);

                if (absent)
                {
                    if (existingAbsence == null)
                    {
                        // создаем новую запись
                        var newAbsence = new Absence
                        {
                            StudentId = studentId,
                            ScheduleId = scheduleId,
                            Date = date,
                            IsAbsent = true,
                            LateMinutes = late,
                            Reason = reason,
                            IsExcused = excused,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.Absences.Add(newAbsence);
                    }
                    else
                    {
                        // обновляем существующую
                        existingAbsence.IsAbsent = true;
                        existingAbsence.LateMinutes = late;
                        existingAbsence.Reason = reason;
                        existingAbsence.IsExcused = excused;
                    }
                }
                else
                {
                    // если снята галочка — удаляем запись, если она есть
                    if (existingAbsence != null)
                    {
                        _context.Absences.Remove(existingAbsence);
                    }
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("LessonInstances", new { scheduleId = scheduleId });
        }

        // GET: показати оцінки за урок
        public async Task<IActionResult> ManageGrades(int lessonInstanceId)
        {
            var lesson = await _context.LessonInstances
                .Include(l => l.Schedule)
                    .ThenInclude(s => s.Group)
                .Include(l => l.Grades)
                    .ThenInclude(g => g.Student)
                .FirstOrDefaultAsync(l => l.Id == lessonInstanceId);

            if (lesson == null) return NotFound();

            ViewBag.Lesson = lesson;
            return View(lesson.Grades.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteGrade(int gradeId)
        {
            var grade = await _context.Grades
                .Include(g => g.LessonInstance)
                .FirstOrDefaultAsync(g => g.Id == gradeId);

            if (grade == null) return NotFound();

            int lessonInstanceId = grade.LessonInstanceId;

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageGrades", new { lessonInstanceId });
        }

        public async Task<IActionResult> GradeJournal(string selectedGroup, int? selectedSubjectId)
        {
            var groups = await _context.Groups.ToListAsync();
            ViewBag.Groups = groups;
            ViewBag.SelectedGroup = selectedGroup;

            var subjects = await _context.Subjects.ToListAsync(); // <--- добавляем список предметов
            ViewBag.Subjects = subjects;
            ViewBag.SelectedSubjectId = selectedSubjectId;

            // тут логика выборки студентов и оценок
            var students = new List<Student>();
            var grades = new List<Grades>();

            if (!string.IsNullOrEmpty(selectedGroup))
            {
                var groupEntity = await _context.Groups.FirstOrDefaultAsync(g => g.Name == selectedGroup);
                if (groupEntity != null)
                {
                    students = await _context.Students.Where(s => s.GroupId == groupEntity.Id).ToListAsync();

                    var query = _context.Grades
                                .Include(g => g.LessonInstance)
                                .ThenInclude(l => l.Schedule)
                                .Where(g => g.LessonInstance.Schedule.GroupId == groupEntity.Id);

                    if (selectedSubjectId.HasValue)
                        query = query.Where(g => g.LessonInstance.Schedule.SubjectId == selectedSubjectId.Value);

                    grades = await query.ToListAsync();
                }
            }

            var model = new GradeJournalViewModel
            {
                Students = students,
                Grades = grades
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLessonInstance(int id, bool IsCancelled, LessonType LessonType)
        {
            var lesson = await _context.LessonInstances.FindAsync(id);
            if (lesson == null) return NotFound();

            lesson.IsCancelled = IsCancelled;
            lesson.LessonType = LessonType;

            _context.Update(lesson);
            await _context.SaveChangesAsync();

            return RedirectToAction("LessonInstances", new { scheduleId = lesson.ScheduleId });
        }

    }
}
