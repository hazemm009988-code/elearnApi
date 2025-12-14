using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Models;
using ELearn.Api.Services;
using ELearn.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ELearn.Api.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnrollmentDto>> GetAllEnrollmentsAsync()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            return enrollments.Select(MapToEnrollmentDto).ToList();
        }

        public async Task<EnrollmentDto?> GetEnrollmentByIdAsync(Guid id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Include(e => e.LessonProgresses.Where(lp => !lp.IsDeleted))
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (enrollment == null)
                return null;

            return MapToEnrollmentDto(enrollment);
        }

        public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentRequest request, Guid userId)
        {
            // Use the provided userId instead of request.UserId
            // Check if user exists
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            // Check if course exists
            var course = await _context.Courses.FindAsync(request.CourseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {request.CourseId} not found");

            // Check if user is already enrolled
            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == request.CourseId && !e.IsDeleted);
            
            if (existingEnrollment != null)
                throw new InvalidOperationException("User is already enrolled in this course");

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CourseId = request.CourseId,
                EnrolledAt = DateTime.UtcNow,
                Progress = 0,
                Status = "Active",
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return MapToEnrollmentDto(enrollment);
        }

        public async Task<EnrollmentDto?> UpdateEnrollmentAsync(Guid id, UpdateEnrollmentRequest request)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return null;

            enrollment.Progress = request.Progress.HasValue ? (int)request.Progress.Value : enrollment.Progress;
            enrollment.Status = request.Status ?? enrollment.Status;
            enrollment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetEnrollmentByIdAsync(id);
        }

        public async Task<bool> DeleteEnrollmentAsync(Guid id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return false;

            enrollment.IsDeleted = true;
            enrollment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<LessonProgressDto>> GetLessonProgressByEnrollmentAsync(Guid enrollmentId)
        {
            var lessonProgresses = await _context.LessonProgresses
                .Include(lp => lp.Lesson)
                .Where(lp => lp.EnrollmentId == enrollmentId && !lp.IsDeleted)
                .OrderBy(lp => lp.Lesson.OrderIndex)
                .ToListAsync();

            return lessonProgresses.Select(MapToLessonProgressDto).ToList();
        }

        public async Task<LessonProgressDto?> GetLessonProgressAsync(Guid enrollmentId, Guid lessonId)
        {
            var lessonProgress = await _context.LessonProgresses
                .Include(lp => lp.Lesson)
                .FirstOrDefaultAsync(lp => lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId && !lp.IsDeleted);

            if (lessonProgress == null)
                throw new KeyNotFoundException($"Lesson progress not found for enrollment {enrollmentId} and lesson {lessonId}");

            return MapToLessonProgressDto(lessonProgress);
        }

        public async Task<List<EnrollmentDto>> GetEnrollmentsByUserAsync(Guid userId)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.UserId == userId && !e.IsDeleted)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();

            return enrollments.Select(MapToEnrollmentDto).ToList();
        }

        public async Task<List<EnrollmentDto>> GetEnrollmentsByCourseAsync(Guid courseId)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.CourseId == courseId && !e.IsDeleted)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();

            return enrollments.Select(MapToEnrollmentDto).ToList();
        }

        public async Task<List<CourseEnrollmentDto>> GetUserCourseEnrollmentsAsync(Guid userId)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.UserId == userId && !e.IsDeleted)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();

            return enrollments.Select(e => new CourseEnrollmentDto
            {
                Id = e.Id,
                CourseId = e.CourseId,
                Title = e.Course?.Title,
                CourseDescription = e.Course?.Description,
                CourseThumbnail = e.Course?.ThumbnailUrl,
                EnrollmentDate = e.EnrolledAt,
                Progress = e.Progress,
                Status = e.Status,
                CompletedAt = e.CompletedAt
            }).ToList();
        }

        public async Task<EnrollmentDto?> GetUserEnrollmentForCourseAsync(Guid userId, Guid courseId)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Include(e => e.LessonProgresses.Where(lp => !lp.IsDeleted))
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsDeleted);

            return enrollment == null ? null : MapToEnrollmentDto(enrollment);
        }

        public async Task<LessonProgressDto> UpdateLessonProgressAsync(Guid enrollmentId, Guid lessonId, UpdateLessonProgressRequest request)
        {
            // Check if enrollment exists
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && !e.IsDeleted);
            
            if (enrollment == null)
                throw new KeyNotFoundException($"Enrollment with ID {enrollmentId} not found");

            // Check if lesson exists
            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null)
                throw new KeyNotFoundException($"Lesson with ID {lessonId} not found");

            var lessonProgress = await _context.LessonProgresses
                .FirstOrDefaultAsync(lp => lp.EnrollmentId == enrollmentId && lp.LessonId == lessonId);

            if (lessonProgress == null)
            {
                lessonProgress = new LessonProgress
                {
                    Id = Guid.NewGuid(),
                    EnrollmentId = enrollmentId,
                    LessonId = lessonId,
                    IsCompleted = request.IsCompleted,
                    Progress = (int)request.Progress,
                    CompletedAt = request.IsCompleted ? DateTime.UtcNow : null,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.LessonProgresses.Add(lessonProgress);
            }
            else
            {
                lessonProgress.IsCompleted = request.IsCompleted;
                lessonProgress.Progress = (int)request.Progress;
                lessonProgress.CompletedAt = request.IsCompleted ? DateTime.UtcNow : lessonProgress.CompletedAt;
                lessonProgress.UpdatedAt = DateTime.UtcNow;
            }

            // Update enrollment progress
            await UpdateEnrollmentProgress(enrollment.Id);

            await _context.SaveChangesAsync();

            return MapToLessonProgressDto(lessonProgress);
        }

        public async Task<List<LessonProgressDto>> GetLessonProgressAsync(Guid enrollmentId)
        {
            var lessonProgresses = await _context.LessonProgresses
                .Include(lp => lp.Lesson)
                .Where(lp => lp.EnrollmentId == enrollmentId && !lp.IsDeleted)
                .OrderBy(lp => lp.Lesson.OrderIndex)
                .ToListAsync();

            return lessonProgresses.Select(MapToLessonProgressDto).ToList();
        }

        public async Task<EnrollmentStatsDto> GetEnrollmentStatsAsync()
        {
            var totalEnrollments = await _context.Enrollments.CountAsync(e => !e.IsDeleted);
            var activeEnrollments = await _context.Enrollments.CountAsync(e => !e.IsDeleted && e.Status == "Active");
            var completedEnrollments = await _context.Enrollments.CountAsync(e => !e.IsDeleted && e.Status == "Completed");

            return new EnrollmentStatsDto
            {
                TotalEnrollments = totalEnrollments,
                ActiveEnrollments = activeEnrollments,
                CompletedEnrollments = completedEnrollments,
                AverageProgress = totalEnrollments > 0 ? (decimal)(completedEnrollments * 100) / totalEnrollments : 0,
                TotalCourses = await _context.Courses.CountAsync(c => !c.IsDeleted)
            };
        }

        public async Task<Dictionary<string, object>> GetCourseProgressAsync(Guid userId, Guid courseId)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c.Lessons.Where(l => !l.IsDeleted))
                .Include(e => e.LessonProgresses.Where(lp => !lp.IsDeleted))
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsDeleted);

            if (enrollment == null)
            {
                return new Dictionary<string, object>
                {
                    ["progress"] = 0,
                    ["completedLessons"] = 0,
                    ["totalLessons"] = 0,
                    ["isCompleted"] = false
                };
            }

            var totalLessons = enrollment.Course.Lessons.Count;
            var completedLessons = enrollment.LessonProgresses.Count(lp => lp.IsCompleted);
            var progress = totalLessons > 0 ? (decimal)(completedLessons * 100) / totalLessons : 0;

            return new Dictionary<string, object>
            {
                ["progress"] = progress,
                ["completedLessons"] = completedLessons,
                ["totalLessons"] = totalLessons,
                ["isCompleted"] = enrollment.Status == "Completed"
            };
        }

        public async Task<bool> CompleteCourseAsync(Guid userId, Guid courseId)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsDeleted);

            if (enrollment == null)
                throw new KeyNotFoundException($"Enrollment not found for user {userId} and course {courseId}");

            enrollment.Status = "Completed";
            enrollment.CompletedAt = DateTime.UtcNow;
            enrollment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsCourseCompletedAsync(Guid userId, Guid courseId)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsDeleted);

            return enrollment?.Status == "Completed";
        }

        private async Task UpdateEnrollmentProgress(Guid enrollmentId)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c.Lessons.Where(l => !l.IsDeleted))
                .Include(e => e.LessonProgresses.Where(lp => !lp.IsDeleted))
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && !e.IsDeleted);

            if (enrollment == null || enrollment.Course == null)
                return;

            var totalLessons = enrollment.Course.Lessons.Count;
            var completedLessons = enrollment.LessonProgresses.Count(lp => lp.IsCompleted);
            
            if (totalLessons > 0)
            {
                enrollment.Progress = (int)((completedLessons * 100) / totalLessons);
                
                if (enrollment.Progress >= 100)
                {
                    enrollment.Status = "Completed";
                    enrollment.CompletedAt = DateTime.UtcNow;
                }
                else if (enrollment.Progress > 0)
                {
                    enrollment.Status = "Active";
                }
                
                enrollment.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        private EnrollmentDto MapToEnrollmentDto(Enrollment enrollment)
        {
            return new EnrollmentDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt,
                Progress = enrollment.Progress,
                Status = enrollment.Status,
                CompletedAt = enrollment.CompletedAt,
                CreatedAt = enrollment.CreatedAt,
                UpdatedAt = enrollment.UpdatedAt,
                UserName = $"{enrollment.User?.FirstName} {enrollment.User?.LastName}",
                CourseTitle = enrollment.Course?.Title,
                CourseImage = enrollment.Course?.ThumbnailUrl ?? string.Empty,
                IsDeleted = enrollment.IsDeleted
            };
        }

        private LessonProgressDto MapToLessonProgressDto(LessonProgress lessonProgress)
        {
            return new LessonProgressDto
            {
                Id = lessonProgress.Id,
                EnrollmentId = lessonProgress.EnrollmentId,
                LessonId = lessonProgress.LessonId,
                IsCompleted = lessonProgress.IsCompleted,
                Progress = lessonProgress.Progress,
                CompletedAt = lessonProgress.CompletedAt,
                CreatedAt = lessonProgress.CreatedAt,
                UpdatedAt = lessonProgress.UpdatedAt
            };
        }
    }
}