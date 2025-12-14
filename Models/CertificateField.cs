using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.Models
{
    public class CertificateField
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // text, date, image
        
        [Required]
        [StringLength(100)]
        public string Placeholder { get; set; } = string.Empty;
        
        public int PositionX { get; set; }
        
        public int PositionY { get; set; }
        
        public int Width { get; set; }
        
        public int Height { get; set; }
        
        public string? FontFamily { get; set; }
        
        public int? FontSize { get; set; }
        
        public string? FontColor { get; set; }
        
        public bool IsRequired { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string FieldType { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        
        // Foreign key
        public Guid TemplateId { get; set; }
        
        // Navigation property
        public virtual CertificateTemplate Template { get; set; } = null!;
    }
}