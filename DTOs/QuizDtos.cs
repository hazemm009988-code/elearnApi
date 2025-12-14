using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.DTOs
{
    public class QuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Duration { get; set; }
        public int PassingScore { get; set; }
        public bool IsPublished { get; set; }
        public bool ShuffleQuestions { get; set; }
        public bool AllowRetake { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public Guid? ModuleId { get; set; }
        public string? ModuleTitle { get; set; }
        public int QuestionCount { get; set; }
    }

    public class CreateQuizRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(1, 300)]
        public int Duration { get; set; } = 30;

        [Range(1, 100)]
        public int PassingScore { get; set; } = 70;

        public bool IsPublished { get; set; } = false;
        public bool ShuffleQuestions { get; set; } = false;
        public bool AllowRetake { get; set; } = true;
        public Guid? CourseId { get; set; }
        public Guid? ModuleId { get; set; }
    }

    public class UpdateQuizRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(1, 300)]
        public int? Duration { get; set; } = 30;

        [Range(1, 100)]
        public int? PassingScore { get; set; } = 70;

        public bool? IsPublished { get; set; } = false;
        public bool? ShuffleQuestions { get; set; }
        public bool? AllowRetake { get; set; }
        public Guid? CourseId { get; set; }
        public Guid? ModuleId { get; set; }
    }

    public class QuestionDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string Type { get; set; } = "multiple_choice";
        public string QuestionType { get; set; } = "multiple_choice";
        public int Points { get; set; } = 1;
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public Guid QuizId { get; set; }
        public List<OptionDto> Options { get; set; } = new List<OptionDto>();
    }

    public class CreateQuestionRequest
    {
        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "multiple_choice";

        [StringLength(50)]
        public string QuestionType { get; set; } = "multiple_choice";

        [Range(1, 100)]
        public int Points { get; set; } = 1;

        public int OrderIndex { get; set; }
        public List<CreateOptionRequest> Options { get; set; } = new List<CreateOptionRequest>();
    }

    public class UpdateQuestionRequest
    {
        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "multiple_choice";

        [Range(1, 100)]
        public int? Points { get; set; } = 1;

        public int? OrderIndex { get; set; }
        public List<CreateOptionRequest> Options { get; set; } = new List<CreateOptionRequest>();
    }

    public class OptionDto
    {
        public Guid Id { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class CreateOptionRequest
    {
        [Required]
        public string OptionText { get; set; } = string.Empty;

        public bool IsCorrect { get; set; } = false;
        public int OrderIndex { get; set; }
    }

    public class QuizSubmissionRequest
    {
        public Guid QuizId { get; set; }
        public Dictionary<Guid, Guid> Answers { get; set; } = new Dictionary<Guid, Guid>();
    }

    public class QuizAnswerDto
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public Guid SelectedOptionId { get; set; }
        public string SelectedOptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int Points { get; set; }
    }

    public class QuizResultDto
    {
        public Guid Id { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int Attempts { get; set; }
        public bool Passed { get; set; }
        public DateTime CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public Guid AttemptId { get; set; }
        public int MaxScore { get; set; }
        public int Percentage { get; set; }
        public int AttemptNumber { get; set; }
    }
}