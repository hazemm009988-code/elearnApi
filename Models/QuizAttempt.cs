using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class QuizAttempt
    {
        [Key]
        public Guid Id { get; set; }
        
        public Guid UserId { get; set; }
        public Guid QuizId { get; set; }
        
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public int Percentage { get; set; }
        public bool Passed { get; set; }
        public int AttemptNumber { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Quiz Quiz { get; set; } = null!;
    }
}