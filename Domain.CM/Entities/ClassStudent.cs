using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class ClassStudent
    {
        public int Id { get; set; }
        
        [Required]
        public int ClassId { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public ClassStudentStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ApprovedAt { get; set; }
        
        // Navigation properties
        public virtual Class Class { get; set; } = null!;
        public virtual User Student { get; set; } = null!;
    }
    
    public enum ClassStudentStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Removed = 4
    }
}
