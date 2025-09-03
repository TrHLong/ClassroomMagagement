using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Grade
    {
        public int Id { get; set; }
        
        [Required]
        public int SubmissionId { get; set; }
        
        [Required]
        [Range(0, 10)]
        public decimal Score { get; set; }
        
        public string? Comment { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? GradedAt { get; set; } = DateTime.UtcNow; // Thời gian chấm điểm
        
        // Navigation property
        public virtual Submission Submission { get; set; } = null!;
    }
}
