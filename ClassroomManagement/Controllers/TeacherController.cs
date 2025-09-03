using Microsoft.AspNetCore.Mvc;
using Application.CM.Services;
using Application.CM.DTOs;
using Domain.CM.Entities;
using Domain.CM.Interfaces;

namespace ClassroomManagement.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IUserService _userService;
        private readonly IClassRepository _classRepository;
        private readonly IClassStudentRepository _classStudentRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IAnnouncementRepository _announcementRepository;

        public TeacherController(
            IUserService userService,
            IClassRepository classRepository,
            IClassStudentRepository classStudentRepository,
            ISessionRepository sessionRepository,
            IAttendanceRepository attendanceRepository,
            IAssignmentRepository assignmentRepository,
            ISubmissionRepository submissionRepository,
            IGradeRepository gradeRepository,
            IAnnouncementRepository announcementRepository)
        {
            _userService = userService;
            _classRepository = classRepository;
            _classStudentRepository = classStudentRepository;
            _sessionRepository = sessionRepository;
            _attendanceRepository = attendanceRepository;
            _assignmentRepository = assignmentRepository;
            _submissionRepository = submissionRepository;
            _gradeRepository = gradeRepository;
            _announcementRepository = announcementRepository;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var user = await _userService.GetByIdAsync(userId);
            if (user?.Role != UserRole.Teacher) return RedirectToAction("Login", "Account");

            ViewBag.User = user;

            var classes = await _classRepository.GetByTeacherIdAsync(userId);

            // Tính số đăng ký chờ duyệt theo các lớp của giáo viên
            var pendingCount = 0;
            foreach (var cls in classes)
            {
                var pendings = await _classStudentRepository.GetPendingByClassIdAsync(cls.Id);
                pendingCount += pendings.Count();
            }

            ViewBag.TotalClasses = classes.Count();
            ViewBag.TotalStudents = classes.Sum(c => c.ClassStudents.Count(cs => cs.Status == ClassStudentStatus.Approved));
            ViewBag.PendingRegistrations = pendingCount;
            ViewBag.Classes = classes;

            return View();
        }

        // ===== QUẢN LÝ LỚP HỌC =====
        public async Task<IActionResult> Classes()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classes = await _classRepository.GetByTeacherIdAsync(userId);
            return View(classes);
        }

        [HttpGet]
        public IActionResult CreateClass()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateClass(CreateClassDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = GetCurrentUserId();
            var newClass = new Class
            {
                Name = model.Name,
                Schedule = model.Schedule,
                MaxStudents = model.MaxStudents,
                Semester = model.Semester,
                Location = model.Location,
                Description = model.Description,
                TeacherId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _classRepository.AddAsync(newClass);
            TempData["Message"] = "Tạo lớp thành công!";
            return RedirectToAction("Classes");
        }

        // ===== QUẢN LÝ HỌC VIÊN =====
        public async Task<IActionResult> Students(int classId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var students = await _classStudentRepository.GetByClassIdAsync(classId);
            ViewBag.ClassId = classId;
            return View(students);
        }

        public async Task<IActionResult> StudentDetails(int classStudentId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classStudent = await _classStudentRepository.GetByIdAsync(classStudentId);
            if (classStudent == null) return RedirectToAction("Classes");

            // Kiểm tra xem giáo viên có quyền quản lý lớp này không
            var cls = await _classRepository.GetByIdAsync(classStudent.ClassId);
            if (cls?.TeacherId != userId) return RedirectToAction("Classes");

            ViewBag.ClassStudent = classStudent;
            ViewBag.Class = cls;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ApproveStudent(int classStudentId)
        {
            var classStudent = await _classStudentRepository.GetByIdAsync(classStudentId);
            if (classStudent != null)
            {
                classStudent.Status = ClassStudentStatus.Approved;
                await _classStudentRepository.UpdateAsync(classStudent);
                TempData["Message"] = "Đã duyệt học viên!";
                return RedirectToAction("Students", new { classId = classStudent.ClassId });
            }
            return RedirectToAction("Classes");
        }

        [HttpPost]
        public async Task<IActionResult> RejectStudent(int classStudentId)
        {
            var classStudent = await _classStudentRepository.GetByIdAsync(classStudentId);
            if (classStudent != null)
            {
                classStudent.Status = ClassStudentStatus.Rejected;
                await _classStudentRepository.UpdateAsync(classStudent);
                TempData["Message"] = "Đã từ chối học viên!";
                return RedirectToAction("Students", new { classId = classStudent.ClassId });
            }
            return RedirectToAction("Classes");
        }

        // ===== QUẢN LÝ BUỔI HỌC =====
        public async Task<IActionResult> Sessions(int classId)
        {
            var sessions = await _sessionRepository.GetByClassIdAsync(classId);
            ViewBag.ClassId = classId;
            return View(sessions);
        }

        [HttpGet]
        public IActionResult CreateSession(int classId)
        {
            ViewBag.ClassId = classId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSession(Session model)
        {
            if (!ModelState.IsValid) return View(model);

            // Đảm bảo ClassId được set đúng
            model.ClassId = int.Parse(Request.Form["ClassId"]);
            model.CreatedAt = DateTime.UtcNow;

            await _sessionRepository.AddAsync(model);
            TempData["Message"] = "Tạo buổi học thành công!";
            return RedirectToAction("Sessions", new { classId = model.ClassId });
        }

        // ===== ĐIỂM DANH =====
        public async Task<IActionResult> Attendance(int sessionId)
        {
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session == null) return RedirectToAction("Classes");

            var classStudents = await _classStudentRepository.GetByClassIdAsync(session.ClassId);
            var approvedStudents = classStudents.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();
            var attendances = await _attendanceRepository.GetBySessionIdAsync(sessionId);

            ViewBag.Session = session;
            ViewBag.Students = approvedStudents;
            ViewBag.Attendances = attendances;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttendance(int sessionId, Dictionary<int, AttendanceStatus> attendanceData)
        {
            foreach (var item in attendanceData)
            {
                var attendance = await _attendanceRepository.GetBySessionAndStudentAsync(sessionId, item.Key);
                if (attendance == null)
                {
                    attendance = new Attendance
                    {
                        SessionId = sessionId,
                        StudentId = item.Key,
                        Status = item.Value,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _attendanceRepository.AddAsync(attendance);
                }
                else
                {
                    attendance.Status = item.Value;
                    await _attendanceRepository.UpdateAsync(attendance);
                }
            }

            TempData["Message"] = "Lưu điểm danh thành công!";
            return RedirectToAction("Attendance", new { sessionId });
        }

        // ===== QUẢN LÝ BÀI TẬP =====
        public async Task<IActionResult> Assignments(int classId)
        {
            var assignments = await _assignmentRepository.GetByClassIdAsync(classId);
            ViewBag.ClassId = classId;
            return View(assignments);
        }

        [HttpGet]
        public IActionResult CreateAssignment(int classId)
        {
            ViewBag.ClassId = classId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAssignment(Assignment model, IFormFile? assignmentFile)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                // Lấy thông tin teacher hiện tại
                var teacherId = GetCurrentUserId();
                if (teacherId == 0) return RedirectToAction("Login", "Account");

                string fileUrl = "";
                string fileName = "";

                // Xử lý file upload nếu có
                if (assignmentFile != null && assignmentFile.Length > 0)
                {
                    // Kiểm tra kích thước file (tối đa 50MB)
                    if (assignmentFile.Length > 50 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "File quá lớn. Kích thước tối đa là 50MB.");
                        return View(model);
                    }

                    // Tạo tên file unique
                    var fileExtension = Path.GetExtension(assignmentFile.FileName);
                    var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                    
                    // Lưu file vào wwwroot/uploads/assignments
                    var uploadPath = Path.Combine("wwwroot", "uploads", "assignments");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    
                    var filePath = Path.Combine(uploadPath, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await assignmentFile.CopyToAsync(stream);
                    }
                    
                    fileUrl = $"/uploads/assignments/{uniqueFileName}";
                    fileName = assignmentFile.FileName;
                }

                // Tạo assignment mới với đầy đủ thông tin
                var assignment = new Assignment
                {
                    Title = model.Title,
                    Description = model.Description,
                    ClassId = model.ClassId,
                    TeacherId = teacherId,
                    DueAt = model.DueAt,
                    FileUrl = fileUrl,
                    FileName = fileName,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Lưu vào database
                await _assignmentRepository.AddAsync(assignment);

                TempData["Message"] = "Tạo bài tập thành công!";
                return RedirectToAction("Assignments", new { classId = model.ClassId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo bài tập: " + ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Submissions(int assignmentId)
        {
            var submissions = await _submissionRepository.GetByAssignmentIdAsync(assignmentId);
            ViewBag.AssignmentId = assignmentId;
            return View(submissions);
        }

        [HttpPost]
        public async Task<IActionResult> GradeSubmission(int submissionId, decimal score, string comment)
        {
            // Lấy assignmentId để redirect đúng
            var submission = await _submissionRepository.GetByIdAsync(submissionId);
            if (submission == null) return RedirectToAction("Assignments");

            var grade = new Grade
            {
                SubmissionId = submissionId,
                Score = score,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };

            await _gradeRepository.AddAsync(grade);
            TempData["Message"] = "Chấm điểm thành công!";
            return RedirectToAction("Submissions", new { assignmentId = submission.AssignmentId });
        }

        // ===== QUẢN LÝ THÔNG BÁO =====
        public async Task<IActionResult> Announcements(int classId)
        {
            var announcements = await _announcementRepository.GetByClassIdAsync(classId);
            ViewBag.ClassId = classId;
            return View("Announcements", announcements);
        }

        [HttpGet]
        public IActionResult CreateAnnouncement(int classId)
        {
            ViewBag.ClassId = classId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnnouncement(Announcement model)
        {
            try
            {
                // Debug: Log thông tin nhận được
                Console.WriteLine($"Received model - Title: {model.Title}, Content: {model.Content}, ClassId: {model.ClassId}");
                Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    Console.WriteLine($"ModelState errors: {string.Join(", ", errors)}");
                    return View(model);
                }

                // Lấy thông tin teacher hiện tại
                var teacherId = GetCurrentUserId();
                if (teacherId == 0) return RedirectToAction("Login", "Account");

                Console.WriteLine($"TeacherId: {teacherId}");

                // Tạo announcement mới với đầy đủ thông tin
                var announcement = new Announcement
                {
                    Title = model.Title?.Trim() ?? "",
                    Content = model.Content?.Trim() ?? "",
                    Priority = model.Priority ?? "Normal",
                    Location = model.Location?.Trim() ?? "",
                    ClassId = model.ClassId,
                    TeacherId = teacherId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                Console.WriteLine($"Created announcement object: {announcement.Title}, {announcement.Content}, {announcement.ClassId}");

                // Lưu vào database
                var savedAnnouncement = await _announcementRepository.AddAsync(announcement);
                Console.WriteLine($"Saved announcement with ID: {savedAnnouncement.Id}");

                TempData["Message"] = "Đăng thông báo thành công!";
                return RedirectToAction("Announcements", new { classId = model.ClassId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreateAnnouncement: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo thông báo: " + ex.Message);
                return View(model);
            }
        }

        // ===== BÁO CÁO =====
        public async Task<IActionResult> Reports()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classes = await _classRepository.GetByTeacherIdAsync(userId);
            var totalClasses = classes.Count();
            var totalStudents = classes.Sum(c => c.ClassStudents.Count(cs => cs.Status == ClassStudentStatus.Approved));
            var totalSessions = classes.Sum(c => c.Sessions.Count);
            var totalAssignments = classes.Sum(c => c.Assignments.Count);

            ViewBag.TotalClasses = totalClasses;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalSessions = totalSessions;
            ViewBag.TotalAssignments = totalAssignments;
            ViewBag.Classes = classes;

            return View();
        }

        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            return int.TryParse(userId, out int id) ? id : 0;
        }
    }
}

