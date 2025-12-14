using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Option
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        public string OptionText { get; set; } = string.Empty;
        
        public bool IsCorrect { get; set; } = false;
        
        public int OrderIndex { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        
        // Foreign key
        public Guid QuestionId { get; set; }
        
        // Navigation property
        public virtual Question Question { get; set; } = null!;
    }
}