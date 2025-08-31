using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;

namespace StudentScheduleApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StudentsController(AppDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.AppUser)
                .Include(s => s.Group)
                .ToListAsync();

            var studentViewModels = students.Select(s => new StudentViewModel
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                GroupName = s.Group != null ? s.Group.Name : "—",
                GroupId = s.GroupId,
                Email = s.Email,
                UserName = s.AppUser?.UserName
            }).ToList();

            return View(studentViewModels);
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.AppUser)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null) return NotFound();

            var viewModel = new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                GroupName = student.Group != null ? student.Group.Name : "—",
                GroupId = student.GroupId,
                Email = student.Email,
                UserName = student.AppUser?.UserName
            };

            return View(viewModel);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewBag.Groups = _context.Groups.ToList();
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            // Логируем начало метода
            Console.WriteLine("POST /Students/Create вызван");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState не валиден:");
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                        Console.WriteLine($"{key}: {error.ErrorMessage}");
                }

                ViewBag.Groups = _context.Groups.ToList();
                return View(model);
            }

            Console.WriteLine("ModelState валиден");

            var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail != null)
            {
                Console.WriteLine("Email уже существует");
                ModelState.AddModelError("Email", "Користувач з таким Email вже існує.");
                ViewBag.Groups = _context.Groups.ToList();
                return View(model);
            }

            var existingUserByName = await _userManager.FindByNameAsync(model.UserName);
            if (existingUserByName != null)
            {
                Console.WriteLine("UserName уже существует");
                ModelState.AddModelError("UserName", "Користувач з таким іменем вже існує.");
                ViewBag.Groups = _context.Groups.ToList();
                return View(model);
            }

            Console.WriteLine("Создаём AppUser...");

            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                Console.WriteLine("Ошибка при создании пользователя:");
                foreach (var error in result.Errors)
                    Console.WriteLine(error.Description);

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                ViewBag.Groups = _context.Groups.ToList();
                return View(model);
            }

            Console.WriteLine("Пользователь создан, назначаем роль Student");

            if (!await _roleManager.RoleExistsAsync("Student"))
                await _roleManager.CreateAsync(new IdentityRole("Student"));

            await _userManager.AddToRoleAsync(user, "Student");

            var student = new Student
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Username = model.UserName,
                AppUserId = user.Id,
                GroupId = model.GroupId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            Console.WriteLine("Студент добавлен успешно");

            return RedirectToAction(nameof(Index));
        }




        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.AppUser)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            var model = new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                GroupName = student.Group != null ? student.Group.Name : "—",
                GroupId = student.GroupId,
                Email = student.Email,
                UserName = student.AppUser?.UserName
            };

            ViewBag.Groups = _context.Groups.ToList(); // 👈 добавил
            return View(model);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Groups = _context.Groups.ToList();
                return View(model);
            }

            var student = await _context.Students
                .Include(s => s.AppUser)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            // обновляем Student
            student.FirstName = model.FirstName;
            student.LastName = model.LastName;
            student.Email = model.Email;
            student.Username = model.UserName;
            student.GroupId = model.GroupId;

            // обновляем AppUser
            if (student.AppUser != null)
            {
                student.AppUser.FirstName = model.FirstName;
                student.AppUser.LastName = model.LastName;
                student.AppUser.Email = model.Email;
                student.AppUser.UserName = model.UserName;

                var updateResult = await _userManager.UpdateAsync(student.AppUser);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    ViewBag.Groups = _context.Groups.ToList();
                    return View(model);
                }

                if (!string.IsNullOrEmpty(model.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(student.AppUser);
                    var passwordResult = await _userManager.ResetPasswordAsync(student.AppUser, token, model.Password);
                    if (!passwordResult.Succeeded)
                    {
                        foreach (var error in passwordResult.Errors)
                            ModelState.AddModelError("", error.Description);
                        ViewBag.Groups = _context.Groups.ToList();
                        return View(model);
                    }
                }
            }

            _context.Students.Update(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.AppUser)
                .Include(s => s.Group)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null) return NotFound();

            var viewModel = new StudentViewModel
            {
                Id = student.Id,
                FirstName = student.AppUser.FirstName,
                LastName = student.AppUser.LastName,
                GroupName = student.Group != null ? student.Group.Name : "—",
                Email = student.AppUser.Email
            };

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students
                .Include(s => s.AppUser)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            if (student.AppUser != null)
            {
                var result = await _userManager.DeleteAsync(student.AppUser);
                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Не удалось удалить пользователя.");
                    return View(student);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
