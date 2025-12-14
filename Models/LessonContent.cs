using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class LessonContent
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Type { get; set; } = string.Empty; // video, document, image, audio
        
        [Required]
        public string Url { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public int OrderIndex { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign key
        public Guid LessonId { get; set; }
        
        // Navigation property
        public virtual Lesson Lesson { get; set; } = null!;
    }
}