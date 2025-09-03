using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<Attendance?> GetByIdAsync(int id);
        Task<Attendance?> GetBySessionAndStudentAsync(int sessionId, int studentId);
        Task<IEnumerable<Attendance>> GetBySessionIdAsync(int sessionId);
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId);
        Task<Attendance> AddAsync(Attendance attendance);
        Task<Attendance> UpdateAsync(Attendance attendance);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int sessionId, int studentId);
    }
}
