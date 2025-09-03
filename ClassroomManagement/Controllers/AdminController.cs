using Microsoft.AspNetCore.Mvc;
using Application.CM.Services;
using Domain.CM.Entities;
using Domain.CM.Interfaces;

namespace ClassroomManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IClassRepository _classRepository;
        private readonly IClassStudentRepository _classStudentRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly IEmailTokenRepository _emailTokenRepository;

        public AdminController(
            IUserService userService,
            IClassRepository classRepository,
            IClassStudentRepository classStudentRepository,
            ISessionRepository sessionRepository,
            IAssignmentRepository assignmentRepository,
            IAnnouncementRepository announcementRepository,
            IEmailTokenRepository emailTokenRepository)
        {
            _userService = userService;
            _classRepository = classRepository;
            _classStudentRepository = classStudentRepository;
            _sessionRepository = sessionRepository;
            _assignmentRepository = assignmentRepository;
            _announcementRepository = announcementRepository;
            _emailTokenRepository = emailTokenRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var user = await _userService.GetByIdAsync(userId);
            if (user?.Role != UserRole.Admin) return RedirectToAction("Login", "Account");

            ViewBag.User = user;

            var allUsers = await _userService.GetAllAsync();
            var allClasses = await _classRepository.GetAllAsync();

            // Pending registrations = tổng pending từng lớp
            var pendingCount = 0;
            foreach (var cls in allClasses)
            {
                var pendings = await _classStudentRepository.GetPendingByClassIdAsync(cls.Id);
                pendingCount += pendings.Count();
            }

            var expiredTokens = await _emailTokenRepository.GetExpiredTokensAsync();

            ViewBag.TotalUsers = allUsers.Count();
            ViewBag.TotalStudents = allUsers.Count(u => u.Role == UserRole.Student);
            ViewBag.TotalTeachers = allUsers.Count(u => u.Role == UserRole.Teacher);
            ViewBag.TotalClasses = allClasses.Count();
            ViewBag.PendingRegistrations = pendingCount;
            ViewBag.ExpiredTokens = expiredTokens.Count();

            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userService.GetAllAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> SetUserStatus(int userId, Domain.CM.Entities.UserStatus status)
        {
            await _userService.SetStatusAsync(userId, status);
            TempData["Message"] = "Đã cập nhật trạng thái người dùng!";
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> UserDetails(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            await _userService.DeleteAsync(userId);
            TempData["Message"] = "Đã xóa người dùng!";
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> AllClasses()
        {
            var classes = await _classRepository.GetAllAsync();
            return View(classes);
        }

        public async Task<IActionResult> ClassDetails(int id)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null) return NotFound();
            return View(classEntity);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteClass(int classId)
        {
            await _classRepository.DeleteAsync(classId);
            TempData["Message"] = "Đã xóa lớp học!";
            return RedirectToAction("AllClasses");
        }

        public async Task<IActionResult> PendingRegistrations()
        {
            var result = new List<ClassStudent>();
            var classes = await _classRepository.GetAllAsync();
            foreach (var cls in classes)
            {
                var pendings = await _classStudentRepository.GetPendingByClassIdAsync(cls.Id);
                result.AddRange(pendings);
            }
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveRegistration(int classStudentId)
        {
            var classStudent = await _classStudentRepository.GetByIdAsync(classStudentId);
            if (classStudent != null)
            {
                classStudent.Status = ClassStudentStatus.Approved;
                classStudent.ApprovedAt = DateTime.UtcNow;
                await _classStudentRepository.UpdateAsync(classStudent);
                TempData["Message"] = "Đã duyệt đăng ký!";
            }
            return RedirectToAction("PendingRegistrations");
        }

        [HttpPost]
        public async Task<IActionResult> RejectRegistration(int classStudentId)
        {
            var classStudent = await _classStudentRepository.GetByIdAsync(classStudentId);
            if (classStudent != null)
            {
                classStudent.Status = ClassStudentStatus.Rejected;
                await _classStudentRepository.UpdateAsync(classStudent);
                TempData["Message"] = "Đã từ chối đăng ký!";
            }
            return RedirectToAction("PendingRegistrations");
        }

        public async Task<IActionResult> Reports()
        {
            var allUsers = await _userService.GetAllAsync();
            var allClasses = await _classRepository.GetAllAsync();

            ViewBag.TotalUsers = allUsers.Count();
            ViewBag.TotalStudents = allUsers.Count(u => u.Role == UserRole.Student);
            ViewBag.TotalTeachers = allUsers.Count(u => u.Role == UserRole.Teacher);
            ViewBag.TotalClasses = allClasses.Count();

            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }

        public IActionResult SystemMaintenance()
        {
            return View();
        }

        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            return int.TryParse(userId, out int id) ? id : 0;
        }
    }
}
