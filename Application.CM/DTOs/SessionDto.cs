using System.ComponentModel.DataAnnotations;

namespace Application.CM.DTOs
{
    public class SessionDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Topic { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateSessionDto
    {
        [Required]
        public int ClassId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(200)]
        public string Topic { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class UpdateSessionDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(200)]
        public string Topic { get; set; } = string.Empty;

        public string? Description { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class SessionDetailDto : SessionDto
    {
        public List<AttendanceDto> Attendances { get; set; } = new List<AttendanceDto>();
    }
}
