using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IGradeRepository
    {
        Task<Grade?> GetByIdAsync(int id);
        Task<Grade?> GetBySubmissionIdAsync(int submissionId);
        Task<IEnumerable<Grade>> GetByAssignmentIdAsync(int assignmentId);
        Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Grade>> GetByClassIdAsync(int classId);
        Task<Grade> AddAsync(Grade grade);
        Task<Grade> UpdateAsync(Grade grade);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int submissionId);
    }
}
