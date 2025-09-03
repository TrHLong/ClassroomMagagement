using System.ComponentModel.DataAnnotations;
using Domain.CM.Entities;

namespace Application.CM.DTOs
{
    public class CalendarEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Color { get; set; } = "#007bff";
        public string Type { get; set; } = string.Empty; // Session, Assignment, Deadline
        public int? RelatedId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public bool IsAllDay { get; set; } = false;
    }

    public class CalendarViewDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public UserRole UserRole { get; set; }
        public List<CalendarEventDto> Events { get; set; } = new List<CalendarEventDto>();
        public List<ClassDto> Classes { get; set; } = new List<ClassDto>();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class SessionCalendarDto
    {
        public int SessionId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int PresentCount { get; set; }
        public int LateCount { get; set; }
        public int AbsentCount { get; set; }
    }

    public class AssignmentCalendarDto
    {
        public int AssignmentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueAt { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int SubmittedCount { get; set; }
        public int LateCount { get; set; }
        public bool IsOverdue { get; set; }
    }

    public class CalendarFilterDto
    {
        public List<int> ClassIds { get; set; } = new List<int>();
        public List<string> EventTypes { get; set; } = new List<string>(); // Session, Assignment, Deadline
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool ShowSessions { get; set; } = true;
        public bool ShowAssignments { get; set; } = true;
        public bool ShowDeadlines { get; set; } = true;
    }
}
