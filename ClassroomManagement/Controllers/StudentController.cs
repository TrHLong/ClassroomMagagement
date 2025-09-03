using Microsoft.AspNetCore.Mvc;
using Application.CM.Services;
using Application.CM.DTOs;
using Domain.CM.Entities;
using Domain.CM.Interfaces;

namespace ClassroomManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly IUserService _userService;
        private readonly IClassStudentRepository _classStudentRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly IFileService _fileService;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceService _attendanceService;

        public StudentController(
            IUserService userService,
            IClassStudentRepository classStudentRepository,
            ISessionRepository sessionRepository,
            IAttendanceRepository attendanceRepository,
            IAssignmentRepository assignmentRepository,
            ISubmissionRepository submissionRepository,
            IGradeRepository gradeRepository,
            IAnnouncementRepository announcementRepository,
            IFileService fileService,
            IClassRepository classRepository,
            IAttendanceService attendanceService)
        {
            _userService = userService;
            _classStudentRepository = classStudentRepository;
            _sessionRepository = sessionRepository;
            _attendanceRepository = attendanceRepository;
            _assignmentRepository = assignmentRepository;
            _submissionRepository = submissionRepository;
            _gradeRepository = gradeRepository;
            _announcementRepository = announcementRepository;
            _fileService = fileService;
            _classRepository = classRepository;
            _attendanceService = attendanceService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var user = await _userService.GetByIdAsync(userId);
            if (user?.Role != UserRole.Student) return RedirectToAction("Login", "Account");

            ViewBag.User = user;

            try
            {
                // Lấy danh sách lớp đã đăng ký
                var enrolledClasses = await _classStudentRepository.GetByStudentIdAsync(userId);
                
                // Lấy buổi học sắp tới
                var upcomingSessions = new List<Session>();
                foreach (var cs in enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved))
                {
                    var sessions = await _sessionRepository.GetByClassIdAsync(cs.ClassId);
                    upcomingSessions.AddRange(sessions.Where(s => s.Date >= DateTime.UtcNow));
                }

                // Lấy thông báo gần đây
                var recentAnnouncements = new List<Announcement>();
                foreach (var cs in enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved))
                {
                    Console.WriteLine($"Checking class {cs.ClassId} for announcements");
                    var anns = await _announcementRepository.GetRecentByClassIdAsync(cs.ClassId, 5);
                    Console.WriteLine($"Found {anns.Count()} announcements for class {cs.ClassId}");
                    recentAnnouncements.AddRange(anns);
                }
                Console.WriteLine($"Total announcements found: {recentAnnouncements.Count}");

                // Lấy bài tập chưa nộp
                var pendingAssignments = new List<Assignment>();
                foreach (var cs in enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved))
                {
                    var assignments = await _assignmentRepository.GetActiveByClassIdAsync(cs.ClassId);
                    foreach (var assignment in assignments)
                    {
                        var existing = await _submissionRepository.GetByAssignmentAndStudentAsync(assignment.Id, userId);
                        if (existing == null)
                        {
                            pendingAssignments.Add(assignment);
                        }
                    }
                }

                // Lấy điểm số gần đây
                var recentGrades = new List<Grade>();
                var allSubmissions = await _submissionRepository.GetByStudentIdAsync(userId);
                foreach (var submission in allSubmissions)
                {
                    if (submission.Grade != null)
                    {
                        recentGrades.Add(submission.Grade);
                    }
                }

                ViewBag.EnrolledClasses = enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();
                ViewBag.UpcomingSessions = upcomingSessions
                    .OrderBy(s => s.Date)
                    .Take(5)
                    .ToList();
                ViewBag.RecentAnnouncements = recentAnnouncements
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(5)
                    .ToList();
                ViewBag.PendingAssignments = pendingAssignments
                    .OrderBy(a => a.DueAt)
                    .Take(5)
                    .ToList();
                ViewBag.RecentGrades = recentGrades
                    .OrderByDescending(g => g.CreatedAt)
                    .Take(5)
                    .ToList();

                // Thống kê nhanh
                ViewBag.TotalClasses = enrolledClasses.Count(cs => cs.Status == ClassStudentStatus.Approved);
                ViewBag.TotalSessions = upcomingSessions.Count;
                ViewBag.TotalAssignments = pendingAssignments.Count;
                ViewBag.TotalAnnouncements = recentAnnouncements.Count;
            }
            catch (Exception ex)
            {
                // Log lỗi nếu cần
                TempData["Error"] = "Có lỗi xảy ra khi tải dữ liệu dashboard: " + ex.Message;
            }

            return View();
        }

        public async Task<IActionResult> MyClasses()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classes = await _classStudentRepository.GetByStudentIdAsync(userId);
            return View(classes);
        }

        public async Task<IActionResult> ClassDetails(int classId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classStudent = await _classStudentRepository.GetByClassAndStudentAsync(classId, userId);
            if (classStudent?.Status != ClassStudentStatus.Approved)
                return RedirectToAction("MyClasses");

            var sessions = await _sessionRepository.GetByClassIdAsync(classId);
            var announcements = await _announcementRepository.GetByClassIdAsync(classId);
            var assignments = await _assignmentRepository.GetByClassIdAsync(classId);

            ViewBag.Class = classStudent.Class;
            ViewBag.Sessions = sessions;
            ViewBag.Announcements = announcements;
            ViewBag.Assignments = assignments;

            return View();
        }

        public async Task<IActionResult> SubmitAssignmentForm(int assignmentId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null) return RedirectToAction("MyClasses");

            // Kiểm tra xem học viên có trong lớp này không
            var classStudent = await _classStudentRepository.GetByClassAndStudentAsync(assignment.ClassId, userId);
            if (classStudent?.Status != ClassStudentStatus.Approved)
                return RedirectToAction("MyClasses");

            // Kiểm tra xem đã nộp bài chưa
            var existingSubmission = await _submissionRepository.GetByAssignmentAndStudentAsync(assignmentId, userId);
            if (existingSubmission != null)
            {
                TempData["Error"] = "Bạn đã nộp bài cho bài tập này rồi!";
                return RedirectToAction("ClassDetails", new { classId = assignment.ClassId });
            }

            // Kiểm tra hạn nộp
            if (DateTime.UtcNow > assignment.DueAt)
            {
                TempData["Error"] = "Đã quá hạn nộp bài!";
                return RedirectToAction("ClassDetails", new { classId = assignment.ClassId });
            }

            ViewBag.Assignment = assignment;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitAssignment(int assignmentId, IFormFile? submissionFile, string? comment)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null) return RedirectToAction("MyClasses");

            try
            {
                // Kiểm tra hạn nộp
                if (DateTime.UtcNow > assignment.DueAt)
                {
                    ModelState.AddModelError("", "Đã quá hạn nộp bài!");
                    ViewBag.Assignment = assignment;
                    return View();
                }

                // Kiểm tra file upload
                if (submissionFile == null || submissionFile.Length == 0)
                {
                    ModelState.AddModelError("", "Vui lòng chọn file để nộp!");
                    ViewBag.Assignment = assignment;
                    return View();
                }

                // Kiểm tra kích thước file (tối đa 50MB)
                if (submissionFile.Length > 50 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "File quá lớn. Kích thước tối đa là 50MB.");
                    ViewBag.Assignment = assignment;
                    return View();
                }

                // Tạo tên file unique
                var fileExtension = Path.GetExtension(submissionFile.FileName);
                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                
                // Lưu file vào wwwroot/uploads/submissions
                var uploadPath = Path.Combine("wwwroot", "uploads", "submissions");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }
                
                var filePath = Path.Combine(uploadPath, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await submissionFile.CopyToAsync(stream);
                }
                
                var fileUrl = $"/uploads/submissions/{uniqueFileName}";

                // Kiểm tra nộp muộn
                var isLate = DateTime.UtcNow > assignment.DueAt;

                // Tạo submission mới
                var submission = new Submission
                {
                    AssignmentId = assignmentId,
                    StudentId = userId,
                    FileUrl = fileUrl,
                    Comment = comment,
                    SubmittedAt = DateTime.UtcNow,
                    IsLate = isLate
                };

                // Lưu vào database
                await _submissionRepository.AddAsync(submission);

                TempData["Message"] = "Nộp bài thành công!";
                return RedirectToAction("ClassDetails", new { classId = assignment.ClassId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi nộp bài: " + ex.Message);
                ViewBag.Assignment = assignment;
                return View();
            }
        }

        public async Task<IActionResult> Schedule()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var sessions = new List<Session>();
            var classes = await _classStudentRepository.GetByStudentIdAsync(userId);
            foreach (var cs in classes)
            {
                var s = await _sessionRepository.GetByClassIdAsync(cs.ClassId);
                sessions.AddRange(s);
            }
            return View(sessions.OrderBy(s => s.Date));
        }

        public async Task<IActionResult> MyAttendance()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var attendances = await _attendanceRepository.GetByStudentIdAsync(userId);
            return View(attendances);
        }

        // ===== CHUYÊN CẦN CHI TIẾT =====
        public async Task<IActionResult> AttendanceDetails(int classId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classStudent = await _classStudentRepository.GetByClassAndStudentAsync(classId, userId);
            if (classStudent?.Status != ClassStudentStatus.Approved)
                return RedirectToAction("MyClasses");

            try
            {
                var classEntity = await _classRepository.GetByIdAsync(classId);
                var attendanceHistory = await _attendanceService.GetStudentAttendanceHistoryAsync(userId, classId);
                
                ViewBag.Class = classEntity;
                ViewBag.AttendanceHistory = attendanceHistory;
                ViewBag.Semesters = new List<string> { "2024-2025-1", "2024-2025-2", "2025-2026-1" };
                
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("MyClasses");
            }
        }

        public async Task<IActionResult> AttendanceReport(int classId, string semester)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var classStudent = await _classStudentRepository.GetByClassAndStudentAsync(classId, userId);
            if (classStudent?.Status != ClassStudentStatus.Approved)
                return RedirectToAction("MyClasses");

            try
            {
                var report = await _attendanceService.GetStudentAttendanceReportAsync(userId, classId, semester);
                ViewBag.Report = report;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("AttendanceDetails", new { classId });
            }
        }

        // ===== CALENDAR VIEW CHO HỌC VIÊN =====
        public async Task<IActionResult> Calendar()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var enrolledClasses = await _classStudentRepository.GetByStudentIdAsync(userId);
            var approvedClasses = enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();
            var events = new List<CalendarEventDto>();

            foreach (var classStudent in approvedClasses)
            {
                var cls = await _classRepository.GetByIdAsync(classStudent.ClassId);
                if (cls == null) continue;

                // Lấy buổi học
                var sessions = await _sessionRepository.GetByClassIdAsync(cls.Id);
                foreach (var session in sessions)
                {
                    events.Add(new CalendarEventDto
                    {
                        Id = session.Id,
                        Title = $"{cls.Name}: {session.Topic}",
                        Description = session.Description ?? "",
                        Start = session.Date,
                        End = session.Date.AddHours(2),
                        Color = "#007bff",
                        Type = "Session",
                        RelatedId = session.Id,
                        ClassName = cls.Name,
                        IsAllDay = false
                    });
                }

                // Lấy bài tập
                var assignments = await _assignmentRepository.GetByClassIdAsync(cls.Id);
                foreach (var assignment in assignments)
                {
                    // Kiểm tra xem đã nộp chưa
                    var submission = await _submissionRepository.GetByAssignmentAndStudentAsync(assignment.Id, userId);
                    var isSubmitted = submission != null;
                    var isOverdue = DateTime.UtcNow > assignment.DueAt;

                    var color = isSubmitted ? "#28a745" : (isOverdue ? "#dc3545" : "#ffc107");

                    events.Add(new CalendarEventDto
                    {
                        Id = assignment.Id,
                        Title = $"{cls.Name}: {assignment.Title}",
                        Description = assignment.Description,
                        Start = assignment.DueAt,
                        End = assignment.DueAt,
                        Color = color,
                        Type = "Assignment",
                        RelatedId = assignment.Id,
                        ClassName = cls.Name,
                        IsAllDay = true
                    });
                }
            }

            var calendarView = new CalendarViewDto
            {
                UserId = userId,
                UserName = (await _userService.GetByIdAsync(userId))?.Name ?? "",
                UserRole = UserRole.Student,
                Events = events,
                Classes = approvedClasses.Select(cs => new ClassDto 
                { 
                    Id = cs.ClassId, 
                    Name = cs.Class?.Name ?? "", 
                    Schedule = cs.Class?.Schedule ?? "",
                    Semester = cs.Class?.Semester ?? "",
                    Location = cs.Class?.Location ?? ""
                }).ToList(),
                StartDate = DateTime.Today.AddDays(-7),
                EndDate = DateTime.Today.AddDays(30)
            };

            ViewBag.CalendarView = calendarView;
            return View();
        }

        // ===== API CHO CALENDAR HỌC VIÊN =====
        [HttpGet]
        public async Task<IActionResult> GetStudentCalendarEvents(DateTime start, DateTime end, int? classId = null)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return Json(new { success = false, message = "Unauthorized" });

            var events = new List<CalendarEventDto>();
            var enrolledClasses = await _classStudentRepository.GetByStudentIdAsync(userId);
            var approvedClasses = enrolledClasses.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();

            if (classId.HasValue)
            {
                approvedClasses = approvedClasses.Where(cs => cs.ClassId == classId.Value).ToList();
            }

            foreach (var classStudent in approvedClasses)
            {
                var cls = await _classRepository.GetByIdAsync(classStudent.ClassId);
                if (cls == null) continue;

                var sessions = await _sessionRepository.GetByClassIdAsync(cls.Id);
                var filteredSessions = sessions.Where(s => s.Date >= start && s.Date <= end);

                foreach (var session in filteredSessions)
                {
                    events.Add(new CalendarEventDto
                    {
                        Id = session.Id,
                        Title = $"{cls.Name}: {session.Topic}",
                        Description = session.Description ?? "",
                        Start = session.Date,
                        End = session.Date.AddHours(2),
                        Color = "#007bff",
                        Type = "Session",
                        RelatedId = session.Id,
                        ClassName = cls.Name,
                        IsAllDay = false
                    });
                }

                var assignments = await _assignmentRepository.GetByClassIdAsync(cls.Id);
                var filteredAssignments = assignments.Where(a => a.DueAt >= start && a.DueAt <= end);

                foreach (var assignment in filteredAssignments)
                {
                    var submission = await _submissionRepository.GetByAssignmentAndStudentAsync(assignment.Id, userId);
                    var isSubmitted = submission != null;
                    var isOverdue = DateTime.UtcNow > assignment.DueAt;

                    var color = isSubmitted ? "#28a745" : (isOverdue ? "#dc3545" : "#ffc107");

                    events.Add(new CalendarEventDto
                    {
                        Id = assignment.Id,
                        Title = $"{cls.Name}: {assignment.Title}",
                        Description = assignment.Description,
                        Start = assignment.DueAt,
                        End = assignment.DueAt,
                        Color = color,
                        Type = "Assignment",
                        RelatedId = assignment.Id,
                        ClassName = cls.Name,
                        IsAllDay = true
                    });
                }
            }

            return Json(new { success = true, events = events });
        }

        public async Task<IActionResult> Assignments()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var result = new List<Assignment>();
            var classes = await _classStudentRepository.GetByStudentIdAsync(userId);
            foreach (var cs in classes)
            {
                var assignments = await _assignmentRepository.GetByClassIdAsync(cs.ClassId);
                result.AddRange(assignments);
            }
            return View(result);
        }

        public async Task<IActionResult> AssignmentDetails(int assignmentId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            var submission = await _submissionRepository.GetByAssignmentAndStudentAsync(assignmentId, userId);
            var grade = submission != null ? await _gradeRepository.GetBySubmissionIdAsync(submission.Id) : null;

            ViewBag.Assignment = assignment;
            ViewBag.Submission = submission;
            ViewBag.Grade = grade;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SubmitAssignment(int assignmentId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
            if (assignment == null) return RedirectToAction("Assignments");

            ViewBag.Assignment = assignment;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubmitAssignment(int assignmentId, IFormFile file)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn file để nộp";
                return RedirectToAction("SubmitAssignment", new { assignmentId });
            }

            // Kiểm tra kích thước file (50MB)
            if (!_fileService.IsValidFileSize(file.Length, 50 * 1024 * 1024))
            {
                TempData["Error"] = "File quá lớn. Kích thước tối đa là 50MB";
                return RedirectToAction("SubmitAssignment", new { assignmentId });
            }

            try
            {
                using var stream = file.OpenReadStream();
                var fileUrl = await _fileService.UploadFileAsync(stream, file.FileName, file.ContentType);
                
                var submission = new Submission
                {
                    AssignmentId = assignmentId,
                    StudentId = userId,
                    FileUrl = fileUrl,
                    SubmittedAt = DateTime.UtcNow
                };

                await _submissionRepository.AddAsync(submission);
                TempData["Message"] = "Nộp bài tập thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi nộp bài tập: " + ex.Message;
            }

            return RedirectToAction("AssignmentDetails", new { assignmentId });
        }

        public async Task<IActionResult> Grades()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var grades = await _gradeRepository.GetByStudentIdAsync(userId);
            return View(grades);
        }

        public async Task<IActionResult> Announcements()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            // Lấy thông báo từ các lớp đã tham gia
            var announcements = new List<Announcement>();
            var classes = await _classStudentRepository.GetByStudentIdAsync(userId);
            foreach (var cs in classes)
            {
                var anns = await _announcementRepository.GetByClassIdAsync(cs.ClassId);
                announcements.AddRange(anns);
            }
            return View(announcements.OrderByDescending(a => a.CreatedAt));
        }

        public async Task<IActionResult> AnnouncementDetails(int announcementId)
        {
            var announcement = await _announcementRepository.GetByIdAsync(announcementId);
            if (announcement == null) return RedirectToAction("Announcements");

            ViewBag.Announcement = announcement;
            return View();
        }

        public async Task<IActionResult> AvailableClasses()
        {
            // Liệt kê toàn bộ lớp để học viên chọn đăng ký (MVP)
            var classes = await _classRepository.GetAllAsync();
            return View(classes);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForClass(int classId)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var exists = await _classStudentRepository.ExistsAsync(classId, userId);
            if (exists)
            {
                TempData["Error"] = "Bạn đã đăng ký lớp này rồi!";
                return RedirectToAction("AvailableClasses");
            }

            var registration = new ClassStudent
            {
                ClassId = classId,
                StudentId = userId,
                Status = ClassStudentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _classStudentRepository.AddAsync(registration);
            TempData["Message"] = "Đăng ký lớp thành công! Vui lòng chờ giáo viên duyệt.";
            
            return RedirectToAction("AvailableClasses");
        }

        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            return int.TryParse(userId, out int id) ? id : 0;
        }
    }
}
