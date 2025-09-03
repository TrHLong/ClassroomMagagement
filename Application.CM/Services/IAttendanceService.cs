using Application.CM.DTOs;
using Domain.CM.Entities;

namespace Application.CM.Services
{
    public interface IAttendanceService
    {
        Task<Attendance> AddAsync(Attendance attendance);
        Task<Attendance?> GetByIdAsync(int id);
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Attendance>> GetBySessionIdAsync(int sessionId);
        Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId);
        Task<Attendance> UpdateAsync(Attendance attendance);
        Task DeleteAsync(int id);
        
        // Chức năng đánh giá chuyên cần
        Task<StudentAttendanceReportDto> GetStudentAttendanceReportAsync(int studentId, int classId, string semester);
        Task<ClassAttendanceReportDto> GetClassAttendanceReportAsync(int classId, string semester);
        Task<SessionAttendanceDto> GetSessionAttendanceReportAsync(int sessionId);
        Task<Attendance> UpdateAttendanceWithReasonAsync(UpdateAttendanceDto updateDto);
        Task<decimal> CalculateStudentAttendanceRateAsync(int studentId, int classId, string semester);
        Task<decimal> CalculateClassAttendanceRateAsync(int classId, string semester);
        Task<string> GetAttendanceGradeAsync(decimal attendanceRate);
        Task<IEnumerable<AttendanceDto>> GetStudentAttendanceHistoryAsync(int studentId, int classId);
    }
}

