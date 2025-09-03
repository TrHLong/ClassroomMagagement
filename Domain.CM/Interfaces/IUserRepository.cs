using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllAsync();
        Task<IEnumerable<User>> GetStudentsByClassAsync(int classId);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> NameExistsAsync(string name);
        Task<bool> PhoneExistsAsync(string phone);
        Task<User?> GetByNameAndPhoneAsync(string name, string phone);
        Task<IEnumerable<User>> GetPendingStudentsAsync();
    }
}
