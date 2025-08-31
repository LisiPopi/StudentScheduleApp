using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentScheduleApp.Models;
using StudentScheduleApp.Data; // если нужна работа с БД через контекст

namespace StudentScheduleApp.Controllers
{
    [Authorize(Roles = "Admin")] // доступ только для админов
    public class AdminPanelController : Controller
    {
        private readonly AppDbContext _context;

        public AdminPanelController(AppDbContext context)
        {
            _context = context;
        }

        // Главная страница админ панели
        public IActionResult Dashboard()
        {
            return RedirectToAction("Index", "Home");
        }

        // Список учителей
        public IActionResult Teachers()
        {
            var teachers = _context.Teachers.ToList();
            return View(teachers);
        }

        // Список студентов
        public IActionResult Students()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // Список аудиторий
        public IActionResult Classrooms()
        {
            var classrooms = _context.Classrooms.ToList();
            return View(classrooms);
        }

        // Полезно: редирект на Dashboard при переходе на Index
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }
    }
}
