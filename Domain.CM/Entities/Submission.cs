using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Submission
    {
        public int Id { get; set; }
        
        [Required]
        public int AssignmentId { get; set; }
        
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public string FileUrl { get; set; } = string.Empty;
        
        public string? Comment { get; set; }
        
        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsLate { get; set; } = false; // Nộp muộn hay không
        
        // Navigation properties
        public virtual Assignment Assignment { get; set; } = null!;
        public virtual User Student { get; set; } = null!;
        public virtual Grade? Grade { get; set; }
    }
}
