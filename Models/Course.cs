using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Course
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? Image { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = "beginner"; // beginner, intermediate, advanced
        
        public int Duration { get; set; } // in hours
        
        [Range(0, 999999.99)]
        public decimal Price { get; set; }
        
        public bool IsPublished { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public string Level { get; set; } = "beginner"; // beginner, intermediate, advanced
        public string Language { get; set; } = "en"; // en, fr, es, etc.
        public string? ThumbnailUrl { get; set; }
        public string? VideoUrl { get; set; }
        public bool IsDeleted { get; set; } = false;
        
        // Foreign keys
        public Guid InstructorId { get; set; }
        public Guid? CategoryId { get; set; }
        
        // Navigation properties
        public virtual User Instructor { get; set; } = null!;
        public virtual Category? Category { get; set; }
        public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}