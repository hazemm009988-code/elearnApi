using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearn.Api.Data;
using ELearn.Api.DTOs;
using ELearn.Api.Models;
using ELearn.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ELearn.Api.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CourseSearchResponse> GetCoursesAsync(CourseSearchRequest request)
        {
            return await SearchCoursesAsync(request);
        }

        public async Task<CourseDto?> GetCourseByIdAsync(Guid id)
        {
            var course = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons.Where(l => !l.IsDeleted))
                .Include(c => c.Quizzes.Where(q => q.IsPublished))
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (course == null)
                throw new KeyNotFoundException($"Course with ID {id} not found");

            return MapToCourseDto(course);
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseRequest request, Guid instructorId)
        {
            // Validate instructor exists
            var instructor = await _context.Users.FindAsync(instructorId);
            if (instructor == null)
                throw new KeyNotFoundException($"Instructor with ID {instructorId} not found");

            // Validate category exists
            var category = await _context.Categories.FindAsync(request.CategoryId);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {request.CategoryId} not found");

            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                CategoryId = request.CategoryId,
                InstructorId = instructorId,
                Price = request.Price,
                Duration = request.Duration,
                Level = request.Level,
                Language = request.Language,
                ThumbnailUrl = request.ThumbnailUrl,
                VideoUrl = request.VideoUrl,
                IsPublished = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return MapToCourseDto(course);
        }

        public async Task<CourseDto?> UpdateCourseAsync(Guid id, UpdateCourseRequest request)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {id} not found");

            // Validate category if provided
            if (request.CategoryId.HasValue)
            {
                var category = await _context.Categories.FindAsync(request.CategoryId.Value);
                if (category == null)
                    throw new KeyNotFoundException($"Category with ID {request.CategoryId.Value} not found");
                course.CategoryId = request.CategoryId.Value;
            }

            course.Title = request.Title ?? course.Title;
            course.Description = request.Description ?? course.Description;
            course.Price = request.Price ?? course.Price;
            course.Duration = request.Duration ?? course.Duration;
            course.Level = request.Level ?? course.Level;
            course.Language = request.Language ?? course.Language;
            course.ThumbnailUrl = request.ThumbnailUrl ?? course.ThumbnailUrl;
            course.VideoUrl = request.VideoUrl ?? course.VideoUrl;
            course.IsPublished = request.IsPublished ?? course.IsPublished;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetCourseByIdAsync(id);
        }

        public async Task<bool> DeleteCourseAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {id} not found");

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(Guid instructorId)
        {
            var courses = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Where(c => c.InstructorId == instructorId && !c.IsDeleted)
                .ToListAsync();

            return courses.Select(MapToCourseDto).ToList();
        }

        public async Task<List<CourseDto>> GetCoursesByCategoryAsync(Guid categoryId)
        {
            var courses = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Where(c => c.CategoryId == categoryId && !c.IsDeleted)
                .ToListAsync();

            return courses.Select(MapToCourseDto).ToList();
        }

        public async Task<CourseSearchResponse> SearchCoursesAsync(CourseSearchRequest request)
        {
            var query = _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Where(c => !c.IsDeleted);

            // Apply filters
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(c => 
                    c.Title.Contains(request.SearchTerm) || 
                    c.Description.Contains(request.SearchTerm));
            }

            if (request.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == request.CategoryId.Value);
            }

            if (request.InstructorId.HasValue)
            {
                query = query.Where(c => c.InstructorId == request.InstructorId.Value);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(c => c.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(c => c.Price <= request.MaxPrice.Value);
            }

            if (!string.IsNullOrEmpty(request.Level))
            {
                query = query.Where(c => c.Level == request.Level);
            }

            if (!string.IsNullOrEmpty(request.Language))
            {
                query = query.Where(c => c.Language == request.Language);
            }

            if (request.IsPublished.HasValue)
            {
                query = query.Where(c => c.IsPublished == request.IsPublished.Value);
            }

            // Apply sorting
            query = request.SortBy?.ToLower() switch
            {
                "title" => request.SortDescending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title),
                "price" => request.SortDescending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price),
                "created" => request.SortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                _ => query.OrderBy(c => c.Title)
            };

            var totalCount = await query.CountAsync();

            // Apply pagination
            var courses = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new CourseSearchResponse
            {
                Courses = courses.Select(MapToCourseDto).ToList(),
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return categories.Select(MapToCategoryDto);
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            return categories.Select(MapToCategoryDto).ToList();
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            return MapToCategoryDto(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return MapToCategoryDto(category);
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(Guid id, CreateCategoryRequest request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            category.Name = request.Name;
            category.Description = request.Description;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToCategoryDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            // Check if category has courses
            var hasCourses = await _context.Courses.AnyAsync(c => c.CategoryId == id && !c.IsDeleted);
            if (hasCourses)
                throw new InvalidOperationException("Cannot delete category with existing courses");

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<CourseDto>> GetCoursesByDifficultyAsync(string difficulty)
        {
            var courses = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Where(c => c.Level == difficulty && !c.IsDeleted)
                .ToListAsync();

            return courses.Select(MapToCourseDto).ToList();
        }

        public async Task<List<CourseDto>> GetPopularCoursesAsync(int count = 10)
        {
            var courses = await _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Where(c => !c.IsDeleted && c.IsPublished)
                .OrderByDescending(c => c.CreatedAt)
                .Take(count)
                .ToListAsync();

            return courses.Select(MapToCourseDto).ToList();
        }

        public async Task<List<CourseDto>> GetTopRatedCoursesAsync(int count = 10)
        {
            // For now, return popular courses since we don't have rating system yet
            return await GetPopularCoursesAsync(count);
        }

        public async Task<Dictionary<string, object>> GetCourseStatsAsync()
        {
            var totalCourses = await _context.Courses.CountAsync(c => !c.IsDeleted);
            var publishedCourses = await _context.Courses.CountAsync(c => !c.IsDeleted && c.IsPublished);
            var totalCategories = await _context.Categories.CountAsync(c => !c.IsDeleted);

            return new Dictionary<string, object>
            {
                ["totalCourses"] = totalCourses,
                ["publishedCourses"] = publishedCourses,
                ["totalCategories"] = totalCategories
            };
        }

        public async Task<bool> RemoveQuizFromCourseAsync(Guid courseId, Guid quizId)
        {
            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null)
                throw new KeyNotFoundException($"Quiz with ID {quizId} not found");

            if (quiz.CourseId != courseId)
                throw new InvalidOperationException($"Quiz {quizId} is not associated with course {courseId}");

            quiz.CourseId = null;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<QuizDto>> GetQuizzesForCourseAsync(Guid courseId)
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.Module)
                .Where(q => q.CourseId == courseId && q.IsPublished)
                .ToListAsync();

            return quizzes.Select(MapToQuizDto).ToList();
        }

        public async Task<bool> AddQuizToCourseAsync(Guid courseId, Guid quizId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {courseId} not found");

            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null)
                throw new KeyNotFoundException($"Quiz with ID {quizId} not found");

            quiz.CourseId = courseId;
            await _context.SaveChangesAsync();

            return true;
        }

        private CourseDto MapToCourseDto(Course course)
        {
            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                CategoryId = course.CategoryId,
                CategoryName = course.Category?.Name,
                InstructorId = course.InstructorId,
                InstructorName = $"{course.Instructor?.FirstName} {course.Instructor?.LastName}",
                Price = course.Price,
                Duration = course.Duration,
                Level = course.Level,
                Language = course.Language,
                ThumbnailUrl = course.ThumbnailUrl,
                VideoUrl = course.VideoUrl,
                IsPublished = course.IsPublished,
                LessonCount = course.Lessons?.Count(l => !l.IsDeleted) ?? 0,
                QuizCount = course.Quizzes?.Count(q => q.IsPublished) ?? 0,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
        }

        private QuizDto MapToQuizDto(Quiz quiz)
        {
            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                Description = quiz.Description,
                CourseId = quiz.CourseId,
                ModuleId = quiz.ModuleId,
                Duration = quiz.Duration ?? 30, // Default to 30 if null
                PassingScore = quiz.PassingScore,
                IsPublished = quiz.IsPublished,
                ShuffleQuestions = quiz.ShuffleQuestions,
                AllowRetake = quiz.AllowRetake,
                CreatedAt = quiz.CreatedAt,
                UpdatedAt = quiz.UpdatedAt,
                CourseTitle = quiz.Course?.Title,
                ModuleTitle = quiz.Module?.Title
            };
        }

        private CategoryDto MapToCategoryDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }
    }
}