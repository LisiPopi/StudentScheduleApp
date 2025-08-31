using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentScheduleApp.Controllers
{
    public class GradesController : Controller
    {
        private readonly AppDbContext _context;

        public GradesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var grades = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.LessonInstance)
                    .ThenInclude(li => li.Schedule)
                        .ThenInclude(s => s.Subject)
                .ToListAsync();
            return View(grades);
        }

        public IActionResult Create()
        {
            ViewData["Students"] = _context.Users
                .Where(u => u.Student != null)
                .ToList();

            ViewData["LessonInstances"] = _context.LessonInstances
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Score,Comment,StudentId,LessonInstanceId")] Grades grade)
        {
            if (ModelState.IsValid)
            {
                grade.CreatedAt = DateTime.UtcNow;
                _context.Add(grade);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Students"] = _context.Users
                .Where(u => u.Student != null)
                .ToList();
            ViewData["LessonInstances"] = _context.LessonInstances
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .ToList();

            return View(grade);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _context.Grades
                .Include(g => g.LessonInstance)
                    .ThenInclude(li => li.Schedule)
                        .ThenInclude(s => s.Subject)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (grade == null) return NotFound();

            ViewData["Students"] = _context.Users
                .Where(u => u.Student != null)
                .ToList();
            ViewData["LessonInstances"] = _context.LessonInstances
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .ToList();

            return View(grade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Score,Comment,StudentId,LessonInstanceId")] Grades grade)
        {
            if (id != grade.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grade);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Grades.Any(e => e.Id == grade.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Students"] = _context.Users
                .Where(u => u.Student != null)
                .ToList();
            ViewData["LessonInstances"] = _context.LessonInstances
                .Include(li => li.Schedule)
                    .ThenInclude(s => s.Subject)
                .ToList();

            return View(grade);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.LessonInstance)
                    .ThenInclude(li => li.Schedule)
                        .ThenInclude(s => s.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (grade == null) return NotFound();

            return View(grade);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade != null)
            {
                _context.Grades.Remove(grade);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
