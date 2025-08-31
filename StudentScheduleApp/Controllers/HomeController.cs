using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentScheduleApp.Models;
using System.Diagnostics;

namespace StudentScheduleApp.Controllers
{
    [Authorize] // 🔐 Захищаємо весь контролер
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(); // Ця сторінка тепер доступна лише авторизованим
        }

        public IActionResult Privacy()
        {
            return View(); // Теж захищена
        }

        [AllowAnonymous] // Дозволяємо всім бачити помилки
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
