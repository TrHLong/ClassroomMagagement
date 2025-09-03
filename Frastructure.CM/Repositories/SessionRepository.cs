using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Session?> GetByIdAsync(int id)
        {
            return await _context.Sessions
                .Include(s => s.Class)
                .Include(s => s.Attendances)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Session>> GetByClassIdAsync(int classId)
        {
            return await _context.Sessions
                .Where(s => s.ClassId == classId)
                .OrderBy(s => s.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Session>> GetByClassIdAndDateRangeAsync(int classId, DateTime startDate, DateTime endDate)
        {
            return await _context.Sessions
                .Where(s => s.ClassId == classId && s.Date >= startDate && s.Date <= endDate)
                .OrderBy(s => s.Date)
                .ToListAsync();
        }

        public async Task<Session> AddAsync(Session session)
        {
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task<Session> UpdateAsync(Session session)
        {
            _context.Sessions.Update(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Sessions.FindAsync(id);
            if (entity != null)
            {
                _context.Sessions.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Sessions.AnyAsync(s => s.Id == id);
        }
    }
}
