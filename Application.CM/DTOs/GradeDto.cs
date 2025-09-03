using System.ComponentModel.DataAnnotations;

namespace Application.CM.DTOs
{
    public class GradeDto
    {
        public int Id { get; set; }
        public int GradeId { get; set; } // Thêm
        public int SubmissionId { get; set; }
        public decimal Score { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? GradedAt { get; set; } // Thêm
        public DateTime SubmittedAt { get; set; } // Thêm
        
        // Thông tin bổ sung
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
        public DateTime AssignmentDueDate { get; set; }
        public bool IsLate { get; set; }
    }

    public class StudentGradeReportDto
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; } // Thêm
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty; // Thêm
        public string ClassName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int TotalAssignments { get; set; }
        public int SubmittedAssignments { get; set; }
        public int LateSubmissions { get; set; }
        public decimal AverageScore { get; set; }
        public List<GradeDto> Grades { get; set; } = new List<GradeDto>();
    }

    public class ClassGradeReportDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int TotalAssignments { get; set; }
        public decimal ClassAverageScore { get; set; }
        public List<StudentGradeReportDto> StudentReports { get; set; } = new List<StudentGradeReportDto>();
    }

    public class CreateGradeDto
    {
        [Required]
        public int SubmissionId { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Score { get; set; }

        public string? Comment { get; set; }
    }

    public class UpdateGradeDto
    {
        [Required]
        public int GradeId { get; set; }
        
        [Required]
        public int AssignmentId { get; set; }
        
        [Required]
        [Range(0, 10)]
        public decimal Score { get; set; }
        
        public string? Comment { get; set; }
        
        public string? ReasonForUpdate { get; set; } // Lý do sửa điểm
    }
}
