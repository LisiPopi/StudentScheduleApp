using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;
using StudentScheduleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentScheduleApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TeachersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public TeachersController(AppDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // гарантируем, что роль Teacher существует
        private async Task EnsureTeacherRoleExistsAsync()
        {
            if (!await _roleManager.RoleExistsAsync("Teacher"))
                await _roleManager.CreateAsync(new IdentityRole("Teacher"));
        }

        // GET: Teachers
        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Teachers
                .Include(t => t.AppUser)
                .ToListAsync();

            var teacherViewModels = teachers.Select(t => new TeacherViewModel
            {
                Id = t.Id,
                FirstName = t.FirstName,
                LastName = t.LastName,
                Email = t.Email,
                UserName = t.AppUser?.UserName
            }).ToList();

            return View(teacherViewModels);
        }

        // GET: Teachers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var teacher = await _context.Teachers
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            return View(teacher);
        }

        // GET: Teachers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Teachers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Проверяем, есть ли уже такой email
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Користувач з таким Email вже існує.");
                return View(model);
            }

            // Проверяем, есть ли уже такой UserName
            var existingUserName = await _userManager.FindByNameAsync(model.UserName);
            if (existingUserName != null)
            {
                ModelState.AddModelError("UserName", "Користувач з таким іменем вже існує.");
                return View(model);
            }

            // Создаем AppUser
            var user = new AppUser
            {
                UserName = model.UserName,   // <-- теперь берём UserName из формы
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // Назначаем роль "Teacher"
            await EnsureTeacherRoleExistsAsync();
            await _userManager.AddToRoleAsync(user, "Teacher");

            // Создаем запись в таблице Teachers
            var teacher = new Teacher
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = user.UserName,   // <-- сохраняем UserName в Teachers
                AppUserId = user.Id
            };

            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // GET: Teachers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var teacher = await _context.Teachers
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            var model = new TeacherViewModel
            {
                Id = teacher.Id,
                FirstName = teacher.FirstName,
                LastName = teacher.LastName,
                Email = teacher.Email,
                UserName = teacher.AppUser?.UserName
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TeacherViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var teacher = await _context.Teachers
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            // обновляем Teacher
            teacher.FirstName = model.FirstName;
            teacher.LastName = model.LastName;
            teacher.Email = model.Email;
            teacher.UserName = model.UserName;

            // обновляем AppUser
            if (teacher.AppUser != null)
            {
                teacher.AppUser.FirstName = model.FirstName;
                teacher.AppUser.LastName = model.LastName;
                teacher.AppUser.Email = model.Email;
                teacher.AppUser.UserName = model.UserName;

                var updateResult = await _userManager.UpdateAsync(teacher.AppUser);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(model);
                }

                if (!string.IsNullOrEmpty(model.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(teacher.AppUser);
                    var passwordResult = await _userManager.ResetPasswordAsync(teacher.AppUser, token, model.Password);
                    if (!passwordResult.Succeeded)
                    {
                        foreach (var error in passwordResult.Errors)
                            ModelState.AddModelError("", error.Description);
                        return View(model);
                    }
                }
            }

            _context.Teachers.Update(teacher);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // GET: Teachers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var teacher = await _context.Teachers
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            var viewModel = new TeacherViewModel
            {
                Id = teacher.Id,
                FirstName = teacher.AppUser?.FirstName ?? teacher.FirstName,
                LastName = teacher.AppUser?.LastName ?? teacher.LastName,
                Email = teacher.AppUser?.Email ?? teacher.Email,
                UserName = teacher.AppUser?.UserName
            };

            return View(viewModel);
        }

        // POST: Teachers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            // сначала удаляем Teacher
            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();

            // затем удаляем связанного пользователя
            if (teacher.AppUser != null)
            {
                var result = await _userManager.DeleteAsync(teacher.AppUser);
                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Не удалось удалить пользователя.");
                    var vm = new TeacherViewModel
                    {
                        Id = teacher.Id,
                        FirstName = teacher.AppUser.FirstName,
                        LastName = teacher.AppUser.LastName,
                        Email = teacher.AppUser.Email,
                        UserName = teacher.AppUser.UserName
                    };
                    return View("Delete", vm);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
