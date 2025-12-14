using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class CertificateTemplate
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string TemplateHtml { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? PreviewImage { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public bool IsDefault { get; set; } = false;
        public string? TemplateUrl { get; set; }
        
        public Guid? CourseId { get; set; }
        
        // Navigation properties
        public Course? Course { get; set; }
        public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
        public virtual ICollection<CertificateField> Fields { get; set; } = new List<CertificateField>();
    }
}