using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.DTOs
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? CompletedAt { get; set; }
        public decimal Progress { get; set; }
        public DateTime EnrolledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseImage { get; set; } = string.Empty;
    }

    public class CreateEnrollmentRequest
    {
        [Required]
        public Guid CourseId { get; set; }
    }

    public class UpdateEnrollmentRequest
    {
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        public decimal? Progress { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class LessonProgressDto
    {
        public Guid Id { get; set; }
        public bool IsCompleted { get; set; }
        public decimal Progress { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid UserId { get; set; }
        public Guid LessonId { get; set; }
        public string LessonTitle { get; set; } = string.Empty;
        public Guid EnrollmentId { get; set; }
    }

    public class UpdateLessonProgressRequest
    {
        [Required]
        public Guid LessonId { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        [Range(0, 100)]
        public decimal Progress { get; set; }
    }

    public class EnrollmentStatsDto
    {
        public int TotalEnrollments { get; set; }
        public int ActiveEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public decimal AverageProgress { get; set; }
        public int TotalCourses { get; set; }
    }

    public class CourseEnrollmentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Image { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Progress { get; set; }
        public DateTime EnrolledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string CourseDescription { get; set; } = string.Empty;
        public string CourseThumbnail { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
        public CourseDto? Course { get; set; }
    }
}