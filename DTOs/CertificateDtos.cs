using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.DTOs
{
    public class CertificateDto
    {
        public Guid Id { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string RecipientName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string VerificationCode { get; set; } = string.Empty;
        public string? PdfUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
        public CourseDto? Course { get; set; }
        public Guid? TemplateId { get; set; }
        public string? TemplateName { get; set; }
        public bool IsValid { get; set; }
    }

    public class CreateCertificateRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid CourseId { get; set; }

        public Guid? TemplateId { get; set; }
    }

    public class UpdateCertificateRequest
    {
        public DateTime? ExpiryDate { get; set; }
        public bool? IsValid { get; set; }
    }

    public class CertificateTemplateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TemplateHtml { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? PreviewImage { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public string? TemplateUrl { get; set; }
        public string? CourseTitle { get; set; }
        public List<CertificateFieldDto> Fields { get; set; } = new List<CertificateFieldDto>();
        public Guid? CourseId { get; set; }
    }

    public class CreateCertificateTemplateRequest
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string TemplateHtml { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? PreviewImage { get; set; }
        public string? TemplateUrl { get; set; }
        public bool? IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCertificateTemplateRequest
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string TemplateHtml { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? PreviewImage { get; set; }
        public string? TemplateUrl { get; set; }
        public bool? IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CertificateFieldDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Placeholder { get; set; }
        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string FontFamily { get; set; } = string.Empty;
        public int? FontSize { get; set; }
        public string FontColor { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string FieldType { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public Guid TemplateId { get; set; }
    }

    public class CreateCertificateFieldRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "text";

        public string? Placeholder { get; set; }

        [Required]
        [Range(0, 2000)]
        public int PositionX { get; set; }

        [Required]
        [Range(0, 2000)]
        public int PositionY { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Width { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Height { get; set; }

        [StringLength(100)]
        public string FontFamily { get; set; } = "Arial";

        [Range(8, 72)]
        public int FontSize { get; set; } = 16;

        [StringLength(50)]
        public string FontColor { get; set; } = "#000000";

        public bool IsRequired { get; set; } = true;
    }

    public class VerifyCertificateRequest
    {
        [Required]
        public string CertificateNumber { get; set; } = string.Empty;

        [Required]
        public string VerificationCode { get; set; } = string.Empty;
    }

    public class CertificateStatsDto
    {
        public int TotalCertificates { get; set; }
        public int ValidCertificates { get; set; }
        public int ExpiredCertificates { get; set; }
        public int CertificatesThisMonth { get; set; }
        public int CertificatesThisYear { get; set; }
        public int TotalTemplates { get; set; }
    }
}