using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface IEnrollmentService
    {
        Task<List<EnrollmentDto>> GetAllEnrollmentsAsync();
        Task<EnrollmentDto?> GetEnrollmentByIdAsync(Guid id);
        Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentRequest request, Guid userId);
        Task<EnrollmentDto?> UpdateEnrollmentAsync(Guid id, UpdateEnrollmentRequest request);
        Task<bool> DeleteEnrollmentAsync(Guid id);
        Task<List<EnrollmentDto>> GetEnrollmentsByUserAsync(Guid userId);
        Task<List<EnrollmentDto>> GetEnrollmentsByCourseAsync(Guid courseId);
        Task<List<CourseEnrollmentDto>> GetUserCourseEnrollmentsAsync(Guid userId);
        Task<EnrollmentDto?> GetUserEnrollmentForCourseAsync(Guid userId, Guid courseId);
        Task<LessonProgressDto> UpdateLessonProgressAsync(Guid enrollmentId, Guid lessonId, UpdateLessonProgressRequest request);
        Task<List<LessonProgressDto>> GetLessonProgressAsync(Guid enrollmentId);
        Task<LessonProgressDto?> GetLessonProgressAsync(Guid enrollmentId, Guid lessonId);
        Task<EnrollmentStatsDto> GetEnrollmentStatsAsync();
        Task<Dictionary<string, object>> GetCourseProgressAsync(Guid userId, Guid courseId);
        Task<bool> CompleteCourseAsync(Guid userId, Guid courseId);
        Task<bool> IsCourseCompletedAsync(Guid userId, Guid courseId);
    }
}