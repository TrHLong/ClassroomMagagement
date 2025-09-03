using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly ApplicationDbContext _context;

        public AttendanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _context.Attendances
                .Include(a => a.Session)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Attendance?> GetBySessionAndStudentAsync(int sessionId, int studentId)
        {
            return await _context.Attendances
                .Include(a => a.Session)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.SessionId == sessionId && a.StudentId == studentId);
        }

        public async Task<IEnumerable<Attendance>> GetBySessionIdAsync(int sessionId)
        {
            return await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.SessionId == sessionId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Attendances
                .Include(a => a.Session)
                .Where(a => a.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId)
        {
            return await _context.Attendances
                .Include(a => a.Session)
                .Where(a => a.Session.ClassId == classId)
                .ToListAsync();
        }

        public async Task<Attendance> AddAsync(Attendance attendance)
        {
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            return attendance;
        }

        public async Task<Attendance> UpdateAsync(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
            return attendance;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Attendances.FindAsync(id);
            if (entity != null)
            {
                _context.Attendances.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int sessionId, int studentId)
        {
            return await _context.Attendances.AnyAsync(a => a.SessionId == sessionId && a.StudentId == studentId);
        }
    }
}
