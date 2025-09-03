using System.ComponentModel.DataAnnotations;

namespace Application.CM.DTOs
{
    public class AssignmentDto
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SubmissionCount { get; set; }
    }

    public class CreateAssignmentDto
    {
        [Required]
        public int ClassId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime DueAt { get; set; }
    }

    public class UpdateAssignmentDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime DueAt { get; set; }
    }

    public class AssignmentDetailDto : AssignmentDto
    {
        public List<SubmissionDto> Submissions { get; set; } = new List<SubmissionDto>();
    }
}
