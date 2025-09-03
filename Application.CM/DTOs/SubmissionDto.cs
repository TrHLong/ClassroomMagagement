using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Application.CM.DTOs
{
    public class SubmissionDto
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public DateTime SubmittedAt { get; set; }
        public GradeDto? Grade { get; set; }
    }

    public class CreateSubmissionDto
    {
        [Required]
        public int AssignmentId { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;

        public string? Comment { get; set; }
    }

    public class UpdateSubmissionDto
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        public string? Comment { get; set; }
    }
}
