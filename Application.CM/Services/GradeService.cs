using Application.CM.DTOs;
using Domain.CM.Entities;
using Domain.CM.Interfaces;

namespace Application.CM.Services
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IClassStudentRepository _classStudentRepository;
        private readonly IUserService _userService;
        private readonly IClassRepository _classRepository;

        public GradeService(
            IGradeRepository gradeRepository,
            IAssignmentRepository assignmentRepository,
            ISubmissionRepository submissionRepository,
            IClassStudentRepository classStudentRepository,
            IUserService userService,
            IClassRepository classRepository)
        {
            _gradeRepository = gradeRepository;
            _assignmentRepository = assignmentRepository;
            _submissionRepository = submissionRepository;
            _classStudentRepository = classStudentRepository;
            _userService = userService;
            _classRepository = classRepository;
        }

        public async Task<Grade> AddAsync(Grade grade)
        {
            return await _gradeRepository.AddAsync(grade);
        }

        public async Task<Grade?> GetByIdAsync(int id)
        {
            return await _gradeRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId)
        {
            return await _gradeRepository.GetByStudentIdAsync(studentId);
        }

        public async Task<IEnumerable<Grade>> GetByClassIdAsync(int classId)
        {
            return await _gradeRepository.GetByClassIdAsync(classId);
        }

        public async Task<Grade> UpdateAsync(Grade grade)
        {
            return await _gradeRepository.UpdateAsync(grade);
        }

        public async Task DeleteAsync(int id)
        {
            await _gradeRepository.DeleteAsync(id);
        }

        public async Task<StudentGradeReportDto> GetStudentGradeReportAsync(int studentId, int classId, string semester)
        {
            var student = await _userService.GetByIdAsync(studentId);
            var classEntity = await _classRepository.GetByIdAsync(classId);
            
            if (student == null || classEntity == null)
                throw new ArgumentException("Student or Class not found");

            // Lấy tất cả bài tập của lớp trong kỳ học
            var assignments = await _assignmentRepository.GetByClassIdAsync(classId);
            // Lọc theo semester từ class
            var semesterAssignments = assignments.Where(a => classEntity.Semester == semester).ToList();

            // Lấy tất cả bài nộp của học viên
            var submissions = await _submissionRepository.GetByStudentIdAsync(studentId);
            var classSubmissions = submissions.Where(s => semesterAssignments.Any(a => a.Id == s.AssignmentId)).ToList();

            // Lấy điểm số
            var grades = new List<GradeDto>();
            var totalScore = 0m;
            var gradedCount = 0;

            foreach (var submission in classSubmissions)
            {
                var assignment = semesterAssignments.First(a => a.Id == submission.AssignmentId);
                var grade = await _gradeRepository.GetBySubmissionIdAsync(submission.Id);
                
                var gradeDto = new GradeDto
                {
                    Id = grade?.Id ?? 0,
                    SubmissionId = submission.Id,
                    Score = grade?.Score ?? 0,
                    Comment = grade?.Comment,
                    CreatedAt = grade?.CreatedAt ?? DateTime.UtcNow,
                    StudentName = student.Name,
                    AssignmentTitle = assignment.Title,
                    AssignmentDueDate = assignment.DueAt,
                    IsLate = submission.IsLate
                };
                
                grades.Add(gradeDto);
                
                if (grade != null)
                {
                    totalScore += grade.Score;
                    gradedCount++;
                }
            }

            var averageScore = gradedCount > 0 ? totalScore / gradedCount : 0;
            var lateSubmissions = classSubmissions.Count(s => s.IsLate);

            return new StudentGradeReportDto
            {
                StudentId = studentId,
                StudentName = student.Name,
                ClassName = classEntity.Name,
                Semester = semester,
                TotalAssignments = semesterAssignments.Count,
                SubmittedAssignments = classSubmissions.Count,
                LateSubmissions = lateSubmissions,
                AverageScore = averageScore,
                Grades = grades
            };
        }

        public async Task<ClassGradeReportDto> GetClassGradeReportAsync(int classId, string semester)
        {
            var classEntity = await _classRepository.GetByIdAsync(classId);
            if (classEntity == null)
                throw new ArgumentException("Class not found");

            // Lấy tất cả học viên đã được duyệt
            var classStudents = await _classStudentRepository.GetByClassIdAsync(classId);
            var approvedStudents = classStudents.Where(cs => cs.Status == ClassStudentStatus.Approved).ToList();

            var studentReports = new List<StudentGradeReportDto>();
            var totalClassScore = 0m;
            var totalGradedStudents = 0;

            foreach (var classStudent in approvedStudents)
            {
                var studentReport = await GetStudentGradeReportAsync(classStudent.StudentId, classId, semester);
                studentReports.Add(studentReport);
                
                if (studentReport.AverageScore > 0)
                {
                    totalClassScore += studentReport.AverageScore;
                    totalGradedStudents++;
                }
            }

            var classAverage = totalGradedStudents > 0 ? totalClassScore / totalGradedStudents : 0;

            return new ClassGradeReportDto
            {
                ClassId = classId,
                ClassName = classEntity.Name,
                Semester = semester,
                TotalStudents = approvedStudents.Count,
                TotalAssignments = studentReports.FirstOrDefault()?.TotalAssignments ?? 0,
                ClassAverageScore = classAverage,
                StudentReports = studentReports
            };
        }

        public async Task<Grade> UpdateGradeWithReasonAsync(UpdateGradeDto updateDto)
        {
            var grade = await _gradeRepository.GetByIdAsync(updateDto.GradeId);
            if (grade == null)
                throw new ArgumentException("Grade not found");

            // Lưu lý do sửa điểm vào comment
            var originalComment = grade.Comment;
            var updateReason = !string.IsNullOrEmpty(updateDto.ReasonForUpdate) 
                ? $"[Sửa điểm: {updateDto.ReasonForUpdate}] " 
                : "";
            
            grade.Score = updateDto.Score;
            grade.Comment = updateReason + (updateDto.Comment ?? originalComment);
            
            return await _gradeRepository.UpdateAsync(grade);
        }

        public async Task<decimal> CalculateStudentAverageAsync(int studentId, int classId, string semester)
        {
            var report = await GetStudentGradeReportAsync(studentId, classId, semester);
            return report.AverageScore;
        }

        public async Task<decimal> CalculateClassAverageAsync(int classId, string semester)
        {
            var report = await GetClassGradeReportAsync(classId, semester);
            return report.ClassAverageScore;
        }
    }
}
