using System.ComponentModel.DataAnnotations;

namespace Application.CM.DTOs
{
    public class ClassDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public int MaxStudents { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int CurrentStudentCount { get; set; }
        public string Semester { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateClassDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Schedule { get; set; } = string.Empty;

        [Required]
        [Range(1, 50)]
        public int MaxStudents { get; set; }

        [Required]
        [StringLength(50)]
        public string Semester { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class UpdateClassDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Schedule { get; set; } = string.Empty;

        [Required]
        [Range(1, 50)]
        public int MaxStudents { get; set; }

        [Required]
        [StringLength(50)]
        public string Semester { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class ClassDetailDto : ClassDto
    {
        public List<UserDto> Students { get; set; } = new List<UserDto>();
        public List<SessionDto> Sessions { get; set; } = new List<SessionDto>();
        public List<AssignmentDto> Assignments { get; set; } = new List<AssignmentDto>();
        public List<AnnouncementDto> Announcements { get; set; } = new List<AnnouncementDto>();
    }
}
