using System.ComponentModel.DataAnnotations;
using Domain.CM.Entities;

namespace Application.CM.DTOs
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int AttendanceId { get; set; } // Thêm
        public int SessionId { get; set; }
        public int StudentId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime RecordedAt { get; set; } // Thêm
        
        // Thông tin bổ sung
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty; // Thêm
        public string SessionTopic { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }

    public class StudentAttendanceReportDto
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; } // Thêm
        public string StudentName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty; // Thêm
        public string ClassName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public int PresentCount { get; set; }
        public int LateCount { get; set; }
        public int AbsentCount { get; set; }
        public decimal AttendanceRate { get; set; }
        public string AttendanceGrade { get; set; } = string.Empty; // A, B, C, D, F
        public List<AttendanceDto> Attendances { get; set; } = new List<AttendanceDto>();
    }

    public class ClassAttendanceReportDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int TotalSessions { get; set; }
        public decimal ClassAverageAttendance { get; set; }
        public List<StudentAttendanceReportDto> StudentReports { get; set; } = new List<StudentAttendanceReportDto>();
    }

    public class SessionAttendanceDto
    {
        public int SessionId { get; set; }
        public int ClassId { get; set; } // Thêm
        public string ClassName { get; set; } = string.Empty; // Thêm
        public string TeacherName { get; set; } = string.Empty; // Thêm
        public string SessionTopic { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int LateCount { get; set; }
        public int AbsentCount { get; set; }
        public decimal AttendanceRate { get; set; }
        public Dictionary<AttendanceStatus, int> AttendanceCounts { get; set; } = new Dictionary<AttendanceStatus, int>(); // Thêm
        public List<AttendanceDto> Attendances { get; set; } = new List<AttendanceDto>();
    }

    public class CreateAttendanceDto
    {
        [Required]
        public int SessionId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public AttendanceStatus Status { get; set; }

        public string? Note { get; set; }
    }

    public class UpdateAttendanceDto
    {
        [Required]
        public int AttendanceId { get; set; }
        
        [Required]
        public int SessionId { get; set; }
        
        [Required]
        public AttendanceStatus Status { get; set; }
        
        public string? Note { get; set; }
        
        public string? ReasonForUpdate { get; set; } // Lý do sửa điểm danh
    }

    public class BulkAttendanceDto
    {
        [Required]
        public int SessionId { get; set; }

        public List<CreateAttendanceDto> Attendances { get; set; } = new List<CreateAttendanceDto>();
    }
}
