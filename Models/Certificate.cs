using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class Certificate
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CertificateNumber { get; set; } = string.Empty;
        
        [Required]
        public string RecipientName { get; set; } = string.Empty;
        
        [Required]
        public string CourseTitle { get; set; } = string.Empty;
        
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ExpiryDate { get; set; }
        
        public string? VerificationCode { get; set; }
        
        public string? PdfUrl { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsValid { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        
        // Foreign keys
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public Guid? TemplateId { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
        public virtual CertificateTemplate? Template { get; set; }
    }
}