using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class ClassStudentRepository : IClassStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public ClassStudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ClassStudent?> GetByIdAsync(int id)
        {
            return await _context.ClassStudents
                .Include(cs => cs.Class).ThenInclude(c => c.Teacher)
                .Include(cs => cs.Student)
                .FirstOrDefaultAsync(cs => cs.Id == id);
        }

        public async Task<ClassStudent?> GetByClassAndStudentAsync(int classId, int studentId)
        {
            return await _context.ClassStudents
                .Include(cs => cs.Class).ThenInclude(c => c.Teacher)
                .Include(cs => cs.Student)
                .FirstOrDefaultAsync(cs => cs.ClassId == classId && cs.StudentId == studentId);
        }

        public async Task<IEnumerable<ClassStudent>> GetByClassIdAsync(int classId)
        {
            return await _context.ClassStudents
                .Include(cs => cs.Student)
                .Include(cs => cs.Class).ThenInclude(c => c.Teacher)
                .Where(cs => cs.ClassId == classId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClassStudent>> GetByStudentIdAsync(int studentId)
        {
            return await _context.ClassStudents
                .Include(cs => cs.Class).ThenInclude(c => c.Teacher)
                .Where(cs => cs.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClassStudent>> GetPendingByClassIdAsync(int classId)
        {
            return await _context.ClassStudents
                .Include(cs => cs.Student)
                .Where(cs => cs.ClassId == classId && cs.Status == ClassStudentStatus.Pending)
                .ToListAsync();
        }

        public async Task<ClassStudent> AddAsync(ClassStudent classStudent)
        {
            _context.ClassStudents.Add(classStudent);
            await _context.SaveChangesAsync();
            return classStudent;
        }

        public async Task<ClassStudent> UpdateAsync(ClassStudent classStudent)
        {
            _context.ClassStudents.Update(classStudent);
            await _context.SaveChangesAsync();
            return classStudent;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.ClassStudents.FindAsync(id);
            if (entity != null)
            {
                _context.ClassStudents.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int classId, int studentId)
        {
            return await _context.ClassStudents.AnyAsync(cs => cs.ClassId == classId && cs.StudentId == studentId);
        }
    }
}
