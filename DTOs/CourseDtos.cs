using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.DTOs
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public Guid? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int ModuleCount { get; set; }
        public int EnrollmentCount { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? VideoUrl { get; set; }
        public bool IsDeleted { get; set; }
        public int LessonCount { get; set; }
        public int QuizCount { get; set; }
    }

    public class CreateCourseRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? VideoUrl { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = "beginner";

        public int Duration { get; set; }
        
        [Range(0, 999999.99)]
        public decimal Price { get; set; }

        public bool IsPublished { get; set; } = false;
        public Guid? CategoryId { get; set; }
        public string? Level { get; set; }
        public string? Language { get; set; }
    }

    public class UpdateCourseRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Image { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = "beginner";

        public int? Duration { get; set; }
        
        [Range(0, 999999.99)]
        public decimal? Price { get; set; }

        public bool? IsPublished { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Language { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? Level { get; set; }
    }

    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CourseCount { get; set; }
    }

    public class CreateCategoryRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Image { get; set; }
    }

    public class CourseSearchRequest
    {
        public string? SearchTerm { get; set; }
        public string? Category { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Difficulty { get; set; }
        public string? Level { get; set; }
        public string? Language { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsPublished { get; set; }
        public Guid? InstructorId { get; set; }
        public string? SortBy { get; set; } = "title";
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class CourseSearchResponse
    {
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}