using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentScheduleApp.Data;
using StudentScheduleApp.Models;
using System.Linq;

namespace StudentScheduleApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Получить всех пользователей
        public IActionResult Users()
        {
            var users = _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .ToList();
            return View(users);
        }

        // Получить пользователя по Id
        public IActionResult UserDetails(string id)
        {
            var user = _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefault(u => u.Id == id); // Id у AppUser уже string
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // Удаление пользователя
        public IActionResult DeleteUser(string id)
        {
            var user = _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            if (user.Student != null)
            {
                _context.Students.Remove(user.Student);
            }
            if (user.Teacher != null)
            {
                _context.Teachers.Remove(user.Teacher);
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction("Users");
        }

        // Редактирование пользователя (пример)
        public IActionResult EditUser(string id)
        {
            var user = _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        public IActionResult EditUser(AppUser editedUser)
        {
            var user = _context.Users
                .Include(u => u.Student)
                .Include(u => u.Teacher)
                .FirstOrDefault(u => u.Id == editedUser.Id);

            if (user == null)
            {
                return NotFound();
            }

            user.FirstName = editedUser.FirstName;
            user.LastName = editedUser.LastName;
            user.Email = editedUser.Email;

            _context.SaveChanges();
            return RedirectToAction("Users");
        }
    }
}
