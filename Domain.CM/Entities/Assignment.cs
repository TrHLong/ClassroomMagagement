using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class Assignment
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
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime DueAt { get; set; }
        
        // Thuộc tính tương thích
        public DateTime DueDate => DueAt;
        
        [StringLength(500)]
        public string FileUrl { get; set; } = string.Empty; // URL file bài tập
        
        [StringLength(200)]
        public string FileName { get; set; } = string.Empty; // Tên file gốc
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual Class Class { get; set; } = null!;
        public virtual User Teacher { get; set; } = null!;
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}
