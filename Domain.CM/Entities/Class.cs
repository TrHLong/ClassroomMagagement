using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Class
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; } // Mô tả lớp học
        
        [Required]
        [StringLength(200)]
        public string Schedule { get; set; } = string.Empty; // Ví dụ: "2-4-6, 16h-18h"
        
        [Required]
        public int MaxStudents { get; set; }
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Semester { get; set; } = string.Empty; // Ví dụ: "2024-2025-1"
        
        [StringLength(200)]
        public string? Location { get; set; } // Địa điểm học
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual User Teacher { get; set; } = null!;
        public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
        public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    }
}
