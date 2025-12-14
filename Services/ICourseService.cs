using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface ICourseService
    {
        Task<CourseSearchResponse> GetCoursesAsync(CourseSearchRequest request);
        Task<CourseDto?> GetCourseByIdAsync(Guid id);
        Task<CourseDto> CreateCourseAsync(CreateCourseRequest request, Guid instructorId);
        Task<CourseDto?> UpdateCourseAsync(Guid id, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(Guid id);
        Task<List<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(Guid id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request);
        Task<CategoryDto?> UpdateCategoryAsync(Guid id, CreateCategoryRequest request);
        Task<bool> DeleteCategoryAsync(Guid id);
        Task<List<CourseDto>> GetCoursesByCategoryAsync(Guid categoryId);
        Task<List<CourseDto>> GetCoursesByDifficultyAsync(string difficulty);
        Task<List<CourseDto>> GetPopularCoursesAsync(int count = 10);
        Task<List<CourseDto>> GetTopRatedCoursesAsync(int count = 10);
        Task<Dictionary<string, object>> GetCourseStatsAsync();
        Task<bool> AddQuizToCourseAsync(Guid courseId, Guid quizId);
        Task<bool> RemoveQuizFromCourseAsync(Guid courseId, Guid quizId);
        Task<List<QuizDto>> GetQuizzesForCourseAsync(Guid courseId);
    }
}