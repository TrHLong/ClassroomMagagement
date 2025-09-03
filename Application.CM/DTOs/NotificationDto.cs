using System.ComponentModel.DataAnnotations;

namespace Application.CM.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public NotificationPriority Priority { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        
        // Thông tin bổ sung
        public string UserName { get; set; } = string.Empty;
        public string RelatedEntityType { get; set; } = string.Empty; // Assignment, Session, etc.
        public int? RelatedEntityId { get; set; }
    }

    public class CreateNotificationDto
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        public NotificationType Type { get; set; }
        
        public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;
        
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
    }

    public class NotificationSettingsDto
    {
        public int UserId { get; set; }
        public bool EmailNotifications { get; set; } = true;
        public bool AssignmentDeadlineReminders { get; set; } = true;
        public bool SessionReminders { get; set; } = true;
        public bool GradeNotifications { get; set; } = true;
        public int ReminderHours { get; set; } = 24; // Nhắc nhở trước deadline bao nhiêu giờ
    }

    public enum NotificationType
    {
        AssignmentDeadline = 1,
        SessionReminder = 2,
        GradePosted = 3,
        AttendanceUpdate = 4,
        Announcement = 5,
        System = 6
    }

    public enum NotificationPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Urgent = 4
    }
}

