using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly ApplicationDbContext _context;

        public ClassRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Class?> GetByIdAsync(int id)
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.ClassStudents)
                .Include(c => c.Sessions)
                .Include(c => c.Assignments)
                .Include(c => c.Announcements)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Class>> GetAllAsync()
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.ClassStudents)
                .ToListAsync();
        }

        public async Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.ClassStudents)
                .Include(c => c.Sessions)
                .Include(c => c.Assignments)
                .Where(c => c.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<Class> AddAsync(Class classEntity)
        {
            _context.Classes.Add(classEntity);
            await _context.SaveChangesAsync();
            return classEntity;
        }

        public async Task<Class> UpdateAsync(Class classEntity)
        {
            _context.Classes.Update(classEntity);
            await _context.SaveChangesAsync();
            return classEntity;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Classes.FindAsync(id);
            if (entity != null)
            {
                _context.Classes.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Classes.AnyAsync(c => c.Id == id);
        }

        public async Task<int> GetStudentCountAsync(int classId)
        {
            return await _context.ClassStudents.CountAsync(cs => cs.ClassId == classId && cs.Status == ClassStudentStatus.Approved);
        }
    }
}
