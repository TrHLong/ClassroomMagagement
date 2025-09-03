using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IClassStudentRepository
    {
        Task<ClassStudent?> GetByIdAsync(int id);
        Task<ClassStudent?> GetByClassAndStudentAsync(int classId, int studentId);
        Task<IEnumerable<ClassStudent>> GetByClassIdAsync(int classId);
        Task<IEnumerable<ClassStudent>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<ClassStudent>> GetPendingByClassIdAsync(int classId);
        Task<ClassStudent> AddAsync(ClassStudent classStudent);
        Task<ClassStudent> UpdateAsync(ClassStudent classStudent);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int classId, int studentId);
    }
}
