using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Quiz
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public int PassingScore { get; set; } = 70;
        
        public bool ShuffleQuestions { get; set; } = false;
        
        public bool AllowRetake { get; set; } = true;
        
        public int? Duration { get; set; } // in minutes
        
        public bool IsPublished { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign keys
        public Guid? CourseId { get; set; }
        public Guid? ModuleId { get; set; }
        
        // Navigation properties
        public virtual Course? Course { get; set; }
        public virtual Module? Module { get; set; }
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        public virtual ICollection<QuizResult> Results { get; set; } = new List<QuizResult>();
    }
}