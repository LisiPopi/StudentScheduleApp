using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace StudentScheduleApp.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class ScheduleController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ScheduleController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _context.Schedules
                .Include(s => s.Classroom)
                .Include(s => s.Teacher)
                .Include(s => s.Subject)
                .Include(s => s.Group)
                .OrderBy(s => s.Day)
                .ThenBy(s => s.StartTime)
                .ToListAsync();

            return View(schedules);
        }

        public async Task<IActionResult> Create()
        {
            await PrepareViewData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Schedule schedule)
        {
            if (!ModelState.IsValid)
            {
                await PrepareViewData();
                return View(schedule);
            }

            schedule.CreatedAt = DateTime.Now;
            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id, string returnUrl = null)
        {
            if (id == null) return NotFound();

            var schedule = await _context.Schedules.FindAsync(id);
            if (schedule == null) return NotFound();

            await PrepareViewData();

            ViewData["ReturnUrl"] = returnUrl;

            return View(schedule);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Schedule schedule, string returnUrl = null)
        {
            if (id != schedule.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PrepareViewData();
                return View(schedule);
            }

            try
            {
                _context.Update(schedule);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Schedules.Any(e => e.Id == schedule.Id))
                    return NotFound();
                else
                    throw;
            }

            if (User.IsInRole("Teacher") && !string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }





        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var schedule = await _context.Schedules
                .Include(s => s.Classroom)
                .Include(s => s.Teacher)
                .Include(s => s.Subject)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null) return NotFound();

            return View(schedule);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Absences)
                .Include(s => s.LessonInstances)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule != null)
            {
                // удаляем все Absences
                _context.Absences.RemoveRange(schedule.Absences);

                // при желании можно удалить LessonInstances тоже
                _context.LessonInstances.RemoveRange(schedule.LessonInstances);

                _context.Schedules.Remove(schedule);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task PrepareViewData()
        {
            ViewBag.Groups = new SelectList(await _context.Groups.ToListAsync(), "Id", "Name");
            ViewBag.Subjects = new SelectList(await _context.Subjects.ToListAsync(), "Id", "Name");
            ViewBag.Teachers = new SelectList(await _context.Teachers.ToListAsync(), "Id", "FullName");
            ViewBag.Classrooms = new SelectList(await _context.Classrooms.ToListAsync(), "Id", "Name");
        }
    }
}
