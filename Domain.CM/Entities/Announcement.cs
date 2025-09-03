using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Announcement
    {
        public int Id { get; set; }
        
        [Required]
        public int ClassId { get; set; }
        
        [Required]
        public int TeacherId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Priority { get; set; } = "Normal"; // High, Normal, Low
        
        public bool IsImportant { get; set; } = false; // Thông báo quan trọng
        
        public bool IsUrgent { get; set; } = false; // Thông báo khẩn cấp
        
        [StringLength(200)]
        public string Location { get; set; } = string.Empty; // Địa điểm học
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Class Class { get; set; } = null!;
        public virtual User Teacher { get; set; } = null!;
    }
}
