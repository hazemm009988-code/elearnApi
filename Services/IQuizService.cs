using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface IQuizService
    {
        Task<List<QuizDto>> GetQuizzesAsync();
        Task<QuizDto?> GetQuizByIdAsync(Guid id);
        Task<QuizDto> CreateQuizAsync(CreateQuizRequest request, Guid instructorId);
        Task<QuizDto?> UpdateQuizAsync(Guid id, UpdateQuizRequest request);
        Task<bool> DeleteQuizAsync(Guid id);
        Task<List<QuizDto>> GetQuizzesByCourseAsync(Guid courseId);
        Task<List<QuizDto>> GetQuizzesByLessonAsync(Guid lessonId);
        Task<List<QuestionDto>> GetQuestionsForQuizAsync(Guid quizId);
        Task<QuestionDto> CreateQuestionAsync(CreateQuestionRequest request, Guid quizId);
        Task<QuestionDto?> UpdateQuestionAsync(Guid id, UpdateQuestionRequest request);
        Task<bool> DeleteQuestionAsync(Guid id);
        Task<QuizResultDto> SubmitQuizAsync(QuizSubmissionRequest request, Guid userId);
        Task<List<QuizResultDto>> GetQuizResultsAsync(Guid quizId);
        Task<List<QuizResultDto>> GetUserQuizResultsAsync(Guid userId);
        Task<QuizResultDto?> GetUserQuizResultAsync(Guid userId, Guid quizId);
        Task<bool> CanUserAttemptQuizAsync(Guid userId, Guid quizId);
        Task<int> GetRemainingAttemptsAsync(Guid userId, Guid quizId);
    }
}