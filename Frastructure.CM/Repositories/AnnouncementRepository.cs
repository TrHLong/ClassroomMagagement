using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class AnnouncementRepository : IAnnouncementRepository
    {
        private readonly ApplicationDbContext _context;

        public AnnouncementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Announcement?> GetByIdAsync(int id)
        {
            return await _context.Announcements
                .Include(a => a.Class)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Announcement>> GetByClassIdAsync(int classId)
        {
            return await _context.Announcements
                .Include(a => a.Class)
                .Where(a => a.ClassId == classId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Announcement>> GetRecentByClassIdAsync(int classId, int count = 10)
        {
            return await _context.Announcements
                .Where(a => a.ClassId == classId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Announcement> AddAsync(Announcement announcement)
        {
            _context.Announcements.Add(announcement);
            await _context.SaveChangesAsync();
            return announcement;
        }

        public async Task<Announcement> UpdateAsync(Announcement announcement)
        {
            _context.Announcements.Update(announcement);
            await _context.SaveChangesAsync();
            return announcement;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Announcements.FindAsync(id);
            if (entity != null)
            {
                _context.Announcements.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Announcements.AnyAsync(a => a.Id == id);
        }
    }
}
