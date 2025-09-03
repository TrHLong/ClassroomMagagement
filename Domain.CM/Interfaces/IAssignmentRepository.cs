using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IAssignmentRepository
    {
        Task<Assignment?> GetByIdAsync(int id);
        Task<IEnumerable<Assignment>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Assignment>> GetActiveByClassIdAsync(int classId);
        Task<Assignment> AddAsync(Assignment assignment);
        Task<Assignment> UpdateAsync(Assignment assignment);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
