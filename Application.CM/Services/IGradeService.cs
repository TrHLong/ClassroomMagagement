using Application.CM.DTOs;
using Domain.CM.Entities;

namespace Application.CM.Services
{
    public interface IGradeService
    {
        Task<Grade> AddAsync(Grade grade);
        Task<Grade?> GetByIdAsync(int id);
        Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Grade>> GetByClassIdAsync(int classId);
        Task<Grade> UpdateAsync(Grade grade);
        Task DeleteAsync(int id);
        
        // Chức năng mới
        Task<StudentGradeReportDto> GetStudentGradeReportAsync(int studentId, int classId, string semester);
        Task<ClassGradeReportDto> GetClassGradeReportAsync(int classId, string semester);
        Task<Grade> UpdateGradeWithReasonAsync(UpdateGradeDto updateDto);
        Task<decimal> CalculateStudentAverageAsync(int studentId, int classId, string semester);
        Task<decimal> CalculateClassAverageAsync(int classId, string semester);
    }
}

