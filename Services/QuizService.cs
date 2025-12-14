using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Models;
using ELearn.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ELearn.Api.Services
{
    public class QuizService : IQuizService
    {
        private readonly ApplicationDbContext _context;

        public QuizService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<QuizDto>> GetQuizzesAsync()
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .ToListAsync();

            return quizzes.Select(MapToQuizDto).ToList();
        }

        public async Task<QuizDto?> GetQuizByIdAsync(Guid id)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == id);

            return quiz == null ? null : MapToQuizDto(quiz);
        }

        public async Task<QuizDto> CreateQuizAsync(CreateQuizRequest request, Guid instructorId)
        {
            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Duration = request.Duration,
                CourseId = request.CourseId,
                ModuleId = request.ModuleId,
                PassingScore = request.PassingScore,
                IsPublished = request.IsPublished,
                ShuffleQuestions = request.ShuffleQuestions,
                AllowRetake = request.AllowRetake,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();

            return MapToQuizDto(quiz);
        }

        public async Task<QuizDto?> UpdateQuizAsync(Guid id, UpdateQuizRequest request)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return null;

            quiz.Title = request.Title ?? quiz.Title;
            quiz.Description = request.Description ?? quiz.Description;
            quiz.Duration = request.Duration ?? quiz.Duration;
            quiz.PassingScore = request.PassingScore ?? quiz.PassingScore;
            quiz.IsPublished = request.IsPublished ?? quiz.IsPublished;
            quiz.ShuffleQuestions = request.ShuffleQuestions ?? quiz.ShuffleQuestions;
            quiz.AllowRetake = request.AllowRetake ?? quiz.AllowRetake;
            quiz.ModuleId = request.ModuleId ?? quiz.ModuleId;
            quiz.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToQuizDto(quiz);
        }

        public async Task<bool> DeleteQuizAsync(Guid id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return false;

            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<QuizDto>> GetQuizzesByCourseAsync(Guid courseId)
        {
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .Where(q => q.CourseId == courseId)
                .ToListAsync();

            return quizzes.Select(MapToQuizDto).ToList();
        }

        public async Task<List<QuizDto>> GetQuizzesByLessonAsync(Guid lessonId)
        {
            // Since we're using ModuleId instead of LessonId, we'll filter by ModuleId
            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .Where(q => q.ModuleId == lessonId)
                .ToListAsync();

            return quizzes.Select(MapToQuizDto).ToList();
        }

        public async Task<List<QuestionDto>> GetQuestionsForQuizAsync(Guid quizId)
        {
            var questions = await _context.Questions
                .Include(q => q.Quiz)
                .Where(q => q.QuizId == quizId && !q.IsDeleted)
                .ToListAsync();

            return questions.Select(MapToQuestionDto).ToList();
        }

        public async Task<QuestionDto> CreateQuestionAsync(CreateQuestionRequest request, Guid quizId)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                QuestionText = request.QuestionText,
                QuestionType = request.QuestionType,
                Points = request.Points,
                OrderIndex = request.OrderIndex,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            // Add options if multiple choice
            if (request.Type == "multiple_choice" && request.Options != null)
            {
                foreach (var option in request.Options)
                {
                    var questionOption = new Option
                    {
                        Id = Guid.NewGuid(),
                        QuestionId = question.Id,
                        OptionText = option.OptionText,
                        IsCorrect = option.IsCorrect,
                        OrderIndex = option.OrderIndex,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _context.Options.Add(questionOption);
                }
                await _context.SaveChangesAsync();
            }

            return MapToQuestionDto(question);
        }

        public async Task<QuestionDto?> UpdateQuestionAsync(Guid id, UpdateQuestionRequest request)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
                return null;

            question.QuestionText = request.QuestionText ?? question.QuestionText;
            question.Type = request.Type ?? question.Type;
            question.Points = request.Points ?? question.Points;
            question.OrderIndex = request.OrderIndex ?? question.OrderIndex;
            question.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToQuestionDto(question);
        }

        public async Task<bool> DeleteQuestionAsync(Guid id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
                return false;

            question.IsDeleted = true;
            question.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<QuizResultDto> SubmitQuizAsync(QuizSubmissionRequest request, Guid userId)
        {
            // Validate quiz exists and is published
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && q.IsPublished);

            if (quiz == null)
                throw new InvalidOperationException("Quiz not found or not published");

            // Calculate score
            var totalScore = 0;
            var maxScore = quiz.Questions.Sum(q => q.Points);

            foreach (var answer in request.Answers)
            {
                var question = quiz.Questions.FirstOrDefault(q => q.Id == answer.Key);
                if (question == null) continue;

                var quizAnswer = new QuizAnswerDto
                {
                    QuestionId = answer.Key,
                    SelectedOptionId = answer.Value
                };

                var isCorrect = await IsAnswerCorrect(quizAnswer);
                if (isCorrect)
                    totalScore += question.Points;
            }

            var percentage = maxScore > 0 ? (totalScore * 100) / maxScore : 0;
            var passed = percentage >= quiz.PassingScore;

            // Create attempt record
            var attempt = new QuizAttempt
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                QuizId = request.QuizId,
                Score = totalScore,
                MaxScore = maxScore,
                Percentage = percentage,
                Passed = passed,
                AttemptNumber = 1, // For now, set to 1 since we don't track attempts
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return new QuizResultDto
            {
                AttemptId = attempt.Id,
                QuizId = request.QuizId,
                UserId = userId,
                Score = totalScore,
                MaxScore = maxScore,
                Percentage = percentage,
                Passed = passed,
                AttemptNumber = attempt.AttemptNumber,
                CreatedAt = attempt.CreatedAt
            };
        }

        public async Task<List<QuizResultDto>> GetQuizResultsAsync(Guid quizId)
        {
            var attempts = await _context.QuizAttempts
                .Include(a => a.Quiz)
                .Include(a => a.User)
                .Where(a => a.QuizId == quizId && !a.IsDeleted)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return attempts.Select(a => new QuizResultDto
            {
                AttemptId = a.Id,
                QuizId = a.QuizId,
                UserId = a.UserId,
                Score = a.Score,
                MaxScore = a.MaxScore,
                Percentage = a.Percentage,
                Passed = a.Passed,
                AttemptNumber = a.AttemptNumber,
                CreatedAt = a.CreatedAt
            }).ToList();
        }

        public async Task<List<QuizResultDto>> GetUserQuizResultsAsync(Guid userId)
        {
            var attempts = await _context.QuizAttempts
                .Include(a => a.Quiz)
                .Include(a => a.User)
                .Where(a => a.UserId == userId && !a.IsDeleted)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return attempts.Select(a => new QuizResultDto
            {
                AttemptId = a.Id,
                QuizId = a.QuizId,
                UserId = a.UserId,
                Score = a.Score,
                MaxScore = a.MaxScore,
                Percentage = a.Percentage,
                Passed = a.Passed,
                AttemptNumber = a.AttemptNumber,
                CreatedAt = a.CreatedAt
            }).ToList();
        }

        public async Task<QuizResultDto?> GetUserQuizResultAsync(Guid userId, Guid quizId)
        {
            var attempt = await _context.QuizAttempts
                .Include(a => a.Quiz)
                .Include(a => a.User)
                .Where(a => a.UserId == userId && a.QuizId == quizId && !a.IsDeleted)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();

            if (attempt == null)
                return null;

            return new QuizResultDto
            {
                AttemptId = attempt.Id,
                QuizId = attempt.QuizId,
                UserId = attempt.UserId,
                Score = attempt.Score,
                MaxScore = attempt.MaxScore,
                Percentage = attempt.Percentage,
                Passed = attempt.Passed,
                AttemptNumber = attempt.AttemptNumber,
                CreatedAt = attempt.CreatedAt
            };
        }

        public async Task<bool> CanUserAttemptQuizAsync(Guid userId, Guid quizId)
        {
            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null || !quiz.IsPublished)
                return false;

            // For now, allow unlimited attempts since MaxAttempts is not in the model
            return true;
        }

        public async Task<int> GetRemainingAttemptsAsync(Guid userId, Guid quizId)
        {
            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null || !quiz.IsPublished)
                return 0;

            // Return -1 to indicate unlimited attempts since MaxAttempts is not in the model
            return -1;
        }

        private async Task<bool> IsAnswerCorrect(QuizAnswerDto answer)
        {
            var question = await _context.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == answer.QuestionId && !q.IsDeleted);

            if (question == null)
                return false;

            if (question.QuestionType == "MultipleChoice")
            {
                var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect && !o.IsDeleted);
                return correctOption != null && correctOption.Id == answer.SelectedOptionId;
            }

            // For other question types, implement appropriate logic
            return false;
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

        private QuestionDto MapToQuestionDto(Question question)
        {
            return new QuestionDto
            {
                Id = question.Id,
                QuizId = question.QuizId,
                QuestionText = question.QuestionText,
                QuestionType = question.QuestionType,
                Points = question.Points,
                OrderIndex = question.OrderIndex,
                IsDeleted = question.IsDeleted,
                CreatedAt = question.CreatedAt,
                UpdatedAt = question.UpdatedAt
            };
        }
    }
}