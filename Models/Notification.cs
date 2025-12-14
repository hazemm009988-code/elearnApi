using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Notification
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        public string? Message { get; set; }
        
        [StringLength(50)]
        public string Type { get; set; } = "info"; // info, success, warning, error
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        
        // Foreign keys
        public Guid UserId { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
    }
}