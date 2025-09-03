using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Classes)
                .Include(u => u.ClassStudents)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Classes)
                .Include(u => u.ClassStudents)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .Include(u => u.Classes)
                .Include(u => u.ClassStudents)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetStudentsByClassAsync(int classId)
        {
            return await _context.Users
                .Include(u => u.ClassStudents)
                .Where(u => u.ClassStudents.Any(cs => cs.ClassId == classId && cs.Status == ClassStudentStatus.Approved))
                .ToListAsync();
        }

        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> NameExistsAsync(string name)
        {
            return await _context.Users.AnyAsync(u => u.Name == name);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return false;
            return await _context.Users.AnyAsync(u => u.Phone == phone);
        }

        public async Task<User?> GetByNameAndPhoneAsync(string name, string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return null;
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == name && u.Phone == phone);
        }

        public async Task<IEnumerable<User>> GetPendingStudentsAsync()
        {
            return await _context.Users
                .Where(u => u.Role == UserRole.Student && u.Status == UserStatus.Pending)
                .ToListAsync();
        }
    }
}
