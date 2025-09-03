using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IAnnouncementRepository
    {
        Task<Announcement?> GetByIdAsync(int id);
        Task<IEnumerable<Announcement>> GetByClassIdAsync(int classId);
        Task<IEnumerable<Announcement>> GetRecentByClassIdAsync(int classId, int count = 10);
        Task<Announcement> AddAsync(Announcement announcement);
        Task<Announcement> UpdateAsync(Announcement announcement);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
