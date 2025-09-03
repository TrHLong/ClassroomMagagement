using Application.CM.DTOs;
using Domain.CM.Entities;
using Domain.CM.Interfaces;

namespace Application.CM.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IClassStudentRepository _classStudentRepository;
        private readonly IUserService _userService;
        private readonly IClassRepository _classRepository;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            ISessionRepository sessionRepository,
            IClassStudentRepository classStudentRepository,
            IUserService userService,
            IClassRepository classRepository)
        {
            _attendanceRepository = attendanceRepository;
            _sessionRepository = sessionRepository;
            _classStudentRepository = classStudentRepository;
            _userService = userService;
            _classRepository = classRepository;
        }

        public async Task<Attendance> AddAsync(Attendance attendance)
        {
            return await _attendanceRepository.AddAsync(attendance);
        }

        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _attendanceRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId)
        {
            return await _attendanceRepository.GetByStudentIdAsync(studentId);
        }

        public async Task<IEnumerable<Attendance>> GetBySessionIdAsync(int sessionId)
        {
            return await _attendanceRepository.GetBySessionIdAsync(sessionId);
        }

        public async Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId)
        {
            return await _attendanceRepository.GetByClassIdAsync(classId);
        }

        public async Task<Attendance> UpdateAsync(Attendance attendance)
        {
            return await _attendanceRepository.UpdateAsync(attendance);
        }

        public async Task DeleteAsync(int id)
        {
            await _attendanceRepository.DeleteAsync(id);
        }

        public async Task<StudentAttendanceReportDto> GetStudentAttendanceReportAsync(int studentId, int classId, string semester)
        {
            var student = await _userService.GetByIdAsync(studentId);
            var classEntity = await _classRepository.GetByIdAsync(classId);
            
            if (student == null || classEntity == null)
                throw new ArgumentException("Student or Class not found");

            // Lấy tất cả buổi học của lớp trong kỳ học
            var sessions = await _sessionRepository.GetByClassIdAsync(classId);
            var semesterSessions = sessions.Where(s => classEntity.Semester == semester).ToList();

            // Lấy tất cả điểm danh của học viên
            var attendances = await _attendanceRepository.GetByStudentIdAsync(studentId);
            var classAttendances = attendances.Where(a => semesterSessions.Any(s => s.Id == a.SessionId)).ToList();

            var attendanceDtos = new List<AttendanceDto>();
            var presentCount = 0;
            var lateCount = 0;
            var absentCount = 0;

            foreach (var attendance in classAttendances)
            {
                var session = semesterSessions.First(s => s.Id == attendance.SessionId);
                
                var attendanceDto = new AttendanceDto
                {
                    Id = attendance.Id,
                    SessionId = attendance.SessionId,
                    StudentId = attendance.StudentId,
                    Status = attendance.Status,
                    Note = attendance.Note,
                    CreatedAt = attendance.CreatedAt,
                    StudentName = student.Name,
                    SessionTopic = session.Topic,
                    SessionDate = session.Date,
                    ClassName = classEntity.Name
                };
                
                attendanceDtos.Add(attendanceDto);
                
                switch (attendance.Status)
                {
                    case AttendanceStatus.Present:
                        presentCount++;
                        break;
                    case AttendanceStatus.Late:
                        lateCount++;
                        break;
                    case AttendanceStatus.Absent:
                        absentCount++;
                        break;
                }
            }

            var totalSessions = semesterSessions.Count;
            var attendanceRate = totalSessions > 0 ? (decimal)(presentCount + lateCount) / totalSessions * 100 : 0;
            var attendanceGrade = await GetAttendanceGradeAsync(attendanceRate);

            return new StudentAttendanceReportDto
            {
                StudentId = studentId,
                StudentName = student.Name,
                ClassName = classEntity.Name,
                Semester = semester,
                TotalSessions = totalSessions,
                PresentCount = presentCount,
                LateCount = lateCount,
                AbsentCount = absentCount,
                AttendanceRate = attendanceRate,
                AttendanceGrade = attendanceGrade,
                Attendances = attendanceDtos
            };
        }

        public async Task<ClassAttendanceReportDto> GetClassAttendanceReportAsync(int classId, string semester)
        {
            var classEntity = await _classRepository.GetByIdAsync(classId);
            if (classEntity == null)
                throw new ArgumentException("Class not found");

            // Lấy tất cả học viên đã được duyệt
            var classStudents = await _classStudentRepository.GetByClassIdAsync(classId);
            var approvedStudents = classStudents.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();

            var studentReports = new List<StudentAttendanceReportDto>();
            var totalClassAttendance = 0m;
            var totalGradedStudents = 0;

            foreach (var classStudent in approvedStudents)
            {
                var studentReport = await GetStudentAttendanceReportAsync(classStudent.StudentId, classId, semester);
                studentReports.Add(studentReport);
                
                if (studentReport.TotalSessions > 0)
                {
                    totalClassAttendance += studentReport.AttendanceRate;
                    totalGradedStudents++;
                }
            }

            var classAverage = totalGradedStudents > 0 ? totalClassAttendance / totalGradedStudents : 0;

            return new ClassAttendanceReportDto
            {
                ClassId = classId,
                ClassName = classEntity.Name,
                Semester = semester,
                TotalStudents = approvedStudents.Count,
                TotalSessions = studentReports.FirstOrDefault()?.TotalSessions ?? 0,
                ClassAverageAttendance = classAverage,
                StudentReports = studentReports
            };
        }

        public async Task<SessionAttendanceDto> GetSessionAttendanceReportAsync(int sessionId)
        {
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session == null)
                throw new ArgumentException("Session not found");

            var attendances = await _attendanceRepository.GetBySessionIdAsync(sessionId);
            var classStudents = await _classStudentRepository.GetByClassIdAsync(session.ClassId);
            var approvedStudents = classStudents.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();

            var attendanceDtos = new List<AttendanceDto>();
            var presentCount = 0;
            var lateCount = 0;
            var absentCount = 0;

            foreach (var attendance in attendances)
            {
                var student = await _userService.GetByIdAsync(attendance.StudentId);
                var classEntity = await _classRepository.GetByIdAsync(session.ClassId);
                
                var attendanceDto = new AttendanceDto
                {
                    Id = attendance.Id,
                    SessionId = attendance.SessionId,
                    StudentId = attendance.StudentId,
                    Status = attendance.Status,
                    Note = attendance.Note,
                    CreatedAt = attendance.CreatedAt,
                    StudentName = student?.Name ?? "Unknown",
                    SessionTopic = session.Topic,
                    SessionDate = session.Date,
                    ClassName = classEntity?.Name ?? "Unknown"
                };
                
                attendanceDtos.Add(attendanceDto);
                
                switch (attendance.Status)
                {
                    case AttendanceStatus.Present:
                        presentCount++;
                        break;
                    case AttendanceStatus.Late:
                        lateCount++;
                        break;
                    case AttendanceStatus.Absent:
                        absentCount++;
                        break;
                }
            }

            var totalStudents = approvedStudents.Count;
            var attendanceRate = totalStudents > 0 ? (decimal)(presentCount + lateCount) / totalStudents * 100 : 0;

            return new SessionAttendanceDto
            {
                SessionId = sessionId,
                SessionTopic = session.Topic,
                SessionDate = session.Date,
                TotalStudents = totalStudents,
                PresentCount = presentCount,
                LateCount = lateCount,
                AbsentCount = absentCount,
                AttendanceRate = attendanceRate,
                Attendances = attendanceDtos
            };
        }

        public async Task<Attendance> UpdateAttendanceWithReasonAsync(UpdateAttendanceDto updateDto)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(updateDto.AttendanceId);
            if (attendance == null)
                throw new ArgumentException("Attendance not found");

            // Lưu lý do sửa vào note
            var originalNote = attendance.Note;
            var updateReason = !string.IsNullOrEmpty(updateDto.ReasonForUpdate) 
                ? $"[Sửa điểm danh: {updateDto.ReasonForUpdate}] " 
                : "";
            
            attendance.Status = updateDto.Status;
            attendance.Note = updateReason + (updateDto.Note ?? originalNote);
            
            return await _attendanceRepository.UpdateAsync(attendance);
        }

        public async Task<decimal> CalculateStudentAttendanceRateAsync(int studentId, int classId, string semester)
        {
            var report = await GetStudentAttendanceReportAsync(studentId, classId, semester);
            return report.AttendanceRate;
        }

        public async Task<decimal> CalculateClassAttendanceRateAsync(int classId, string semester)
        {
            var report = await GetClassAttendanceReportAsync(classId, semester);
            return report.ClassAverageAttendance;
        }

        public async Task<string> GetAttendanceGradeAsync(decimal attendanceRate)
        {
            return attendanceRate switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
        }

        public async Task<IEnumerable<AttendanceDto>> GetStudentAttendanceHistoryAsync(int studentId, int classId)
        {
            var attendances = await _attendanceRepository.GetByStudentIdAsync(studentId);
            var classAttendances = new List<AttendanceDto>();

            foreach (var attendance in attendances)
            {
                var session = await _sessionRepository.GetByIdAsync(attendance.SessionId);
                var student = await _userService.GetByIdAsync(studentId);
                var classEntity = await _classRepository.GetByIdAsync(classId);
                
                if (session?.ClassId == classId)
                {
                    var attendanceDto = new AttendanceDto
                    {
                        Id = attendance.Id,
                        SessionId = attendance.SessionId,
                        StudentId = attendance.StudentId,
                        Status = attendance.Status,
                        Note = attendance.Note,
                        CreatedAt = attendance.CreatedAt,
                        StudentName = student?.Name ?? "Unknown",
                        SessionTopic = session.Topic,
                        SessionDate = session.Date,
                        ClassName = classEntity?.Name ?? "Unknown"
                    };
                    
                    classAttendances.Add(attendanceDto);
                }
            }

            return classAttendances.OrderByDescending(a => a.SessionDate);
        }
    }
}

