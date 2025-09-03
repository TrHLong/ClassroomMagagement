using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class GradeRepository : IGradeRepository
    {
        private readonly ApplicationDbContext _context;

        public GradeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Grade?> GetByIdAsync(int id)
        {
            return await _context.Grades
                .Include(g => g.Submission)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Grade?> GetBySubmissionIdAsync(int submissionId)
        {
            return await _context.Grades
                .Include(g => g.Submission)
                .FirstOrDefaultAsync(g => g.SubmissionId == submissionId);
        }

        public async Task<IEnumerable<Grade>> GetByAssignmentIdAsync(int assignmentId)
        {
            return await _context.Grades
                .Include(g => g.Submission)
                .Where(g => g.Submission.AssignmentId == assignmentId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Grades
                .Include(g => g.Submission)
                .Where(g => g.Submission.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Grade>> GetByClassIdAsync(int classId)
        {
            return await _context.Grades
                .Include(g => g.Submission)
                    .ThenInclude(s => s.Assignment)
                .Where(g => g.Submission.Assignment.ClassId == classId)
                .ToListAsync();
        }

        public async Task<Grade> AddAsync(Grade grade)
        {
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return grade;
        }

        public async Task<Grade> UpdateAsync(Grade grade)
        {
            _context.Grades.Update(grade);
            await _context.SaveChangesAsync();
            return grade;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Grades.FindAsync(id);
            if (entity != null)
            {
                _context.Grades.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int submissionId)
        {
            return await _context.Grades.AnyAsync(g => g.SubmissionId == submissionId);
        }
    }
}
