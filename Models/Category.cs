using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? Image { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsDeleted { get; set; }
        
        // Navigation properties
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}