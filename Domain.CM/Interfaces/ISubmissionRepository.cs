using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface ISubmissionRepository
    {
        Task<Submission?> GetByIdAsync(int id);
        Task<Submission?> GetByAssignmentAndStudentAsync(int assignmentId, int studentId);
        Task<IEnumerable<Submission>> GetByAssignmentIdAsync(int assignmentId);
        Task<IEnumerable<Submission>> GetByStudentIdAsync(int studentId);
        Task<Submission> AddAsync(Submission submission);
        Task<Submission> UpdateAsync(Submission submission);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int assignmentId, int studentId);
    }
}
