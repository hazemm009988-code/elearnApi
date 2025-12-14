using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Lesson
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [StringLength(50)]
        public string Type { get; set; } = "video"; // video, text, quiz, assignment
        
        public string? ContentUrl { get; set; }
        
        public string? ContentText { get; set; }
        
        public int Duration { get; set; } // in minutes
        
        public int OrderIndex { get; set; }
        
        public bool IsPreview { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; }
        
        // Foreign key
        public Guid ModuleId { get; set; }
        
        // Navigation properties
        public virtual Module Module { get; set; } = null!;
        public virtual ICollection<LessonContent> Contents { get; set; } = new List<LessonContent>();
        public virtual ICollection<LessonProgress> ProgressRecords { get; set; } = new List<LessonProgress>();
    }
}