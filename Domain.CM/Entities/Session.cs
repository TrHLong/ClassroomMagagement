using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Session
    {
        public int Id { get; set; }
        
        [Required]
        public int ClassId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Topic { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [StringLength(200)]
        public string? Location { get; set; } // Địa điểm buổi học
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Class Class { get; set; } = null!;
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
