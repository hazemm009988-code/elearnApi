using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class LessonProgress
    {
        [Key]
        public Guid Id { get; set; }
        
        public bool IsCompleted { get; set; } = false;
        
        public int Progress { get; set; } = 0; // percentage
        
        public DateTime? CompletedAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; } = false;
        
        // Foreign keys
        public Guid UserId { get; set; }
        public Guid LessonId { get; set; }
        public Guid EnrollmentId { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Lesson Lesson { get; set; } = null!;
        public virtual Enrollment Enrollment { get; set; } = null!;
    }
}