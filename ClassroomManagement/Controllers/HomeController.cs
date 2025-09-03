using System.Diagnostics;
using ClassroomManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Application.CM.Services;
using Domain.CM.Entities;

namespace ClassroomManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
        private readonly string? _adminEmail;

        public HomeController(ILogger<HomeController> logger, IUserService userService, IConfiguration configuration)
        {
            _logger = logger;
            _userService = userService;
            _adminEmail = configuration["AdminSeed:Email"]; // optional
        }

        // Public landing page
        public IActionResult Index()
        {
            return View();
        }

        // Redirect users to the right dashboard based on role
        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userService.GetByIdAsync(int.Parse(userId));
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (user.Role == UserRole.Teacher)
            {
                // Seeded admin goes to Admin dashboard; other teachers to Teacher dashboard
                if (!string.IsNullOrWhiteSpace(_adminEmail) && string.Equals(user.Email, _adminEmail, StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                return RedirectToAction("Dashboard", "Teacher");
            }
            else
            {
                return RedirectToAction("Dashboard", "Student");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
