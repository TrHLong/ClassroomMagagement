using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IClassRepository
    {
        Task<Class?> GetByIdAsync(int id);
        Task<IEnumerable<Class>> GetAllAsync();
        Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId);
        Task<Class> AddAsync(Class classEntity);
        Task<Class> UpdateAsync(Class classEntity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetStudentCountAsync(int classId);
    }
}
