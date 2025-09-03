using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Attendance
    {
        public int Id { get; set; }
        
        [Required]
        public int SessionId { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public AttendanceStatus Status { get; set; }
        
        public string? Note { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow; // Thời gian ghi nhận điểm danh
        
        // Navigation properties
        public virtual Session Session { get; set; } = null!;
        public virtual User Student { get; set; } = null!;
    }
    
    public enum AttendanceStatus
    {
        Present = 1,
        Late = 2,
        Absent = 3
    }
}
