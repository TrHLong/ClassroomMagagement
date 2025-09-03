using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface ISessionRepository
    {
        Task<Session?> GetByIdAsync(int id);
        Task<IEnumerable<Session>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Session>> GetByClassIdAndDateRangeAsync(int classId, DateTime startDate, DateTime endDate);
        Task<Session> AddAsync(Session session);
        Task<Session> UpdateAsync(Session session);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
