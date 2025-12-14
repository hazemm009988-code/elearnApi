using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Question
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        public string QuestionText { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Type { get; set; } = "multiple_choice";
        public string QuestionType { get; set; } = "multiple_choice"; // multiple_choice, true_false, short_answer
        
        public int Points { get; set; } = 1;
        
        public int OrderIndex { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        
        // Foreign key
        public Guid QuizId { get; set; }
        
        // Navigation properties
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<Option> Options { get; set; } = new List<Option>();
    }
}