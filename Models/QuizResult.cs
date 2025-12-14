using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class QuizResult
    {
        [Key]
        public Guid Id { get; set; }
        
        public int Score { get; set; }
        
        public int TotalQuestions { get; set; }
        
        public int CorrectAnswers { get; set; }
        
        public int Attempts { get; set; } = 1;
        
        public bool Passed { get; set; }
        
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int MaxScore { get; set; }
        
        public int Percentage { get; set; }
        
        public int AttemptNumber { get; set; } = 1;
        
        // Foreign keys
        public Guid QuizId { get; set; }
        public Guid UserId { get; set; }
        
        // Navigation properties
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}