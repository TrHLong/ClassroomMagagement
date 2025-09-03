using System.ComponentModel.DataAnnotations;

namespace Domain.CM.Entities
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? Phone { get; set; }
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public UserRole Role { get; set; }
        
        [Required]
        public UserStatus Status { get; set; }
        
        public string? School { get; set; }
        
        public DateTime? DateOfBirth { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual ICollection<Class> Classes { get; set; } = new List<Class>();
        public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();
        public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
    
    public enum UserRole
    {
        Admin = 0,
        Teacher = 1,
        Student = 2
    }
    
    public enum UserStatus
    {
        Pending = 1,
        Active = 2,
        Inactive = 3,
        Banned = 4
    }
}
