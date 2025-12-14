using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Enrollment
    {
        [Key]
        public Guid Id { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; } = "active"; // active, completed, cancelled
        
        public DateTime? CompletedAt { get; set; }
        
        public int Progress { get; set; } = 0; // percentage
        
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        
        // Foreign keys
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
    }
}