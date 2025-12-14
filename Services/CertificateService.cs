using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Models;
using ELearn.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ELearn.Api.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly ApplicationDbContext _context;

        public CertificateService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CertificateDto>> GetAllCertificatesAsync()
        {
            var certificates = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            return certificates.Select(MapToCertificateDto);
        }

        public async Task<CertificateDto> GetCertificateByIdInternalAsync(Guid id)
        {
            var certificate = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .ThenInclude(t => t.Fields.Where(f => !f.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (certificate == null)
                throw new KeyNotFoundException($"Certificate with ID {id} not found");

            return MapToCertificateDto(certificate);
        }

        public async Task<IEnumerable<CertificateDto>> GetCertificatesByUserAsync(Guid userId)
        {
            var certificates = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .Where(c => c.UserId == userId && !c.IsDeleted)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            return certificates.Select(MapToCertificateDto);
        }

        public async Task<IEnumerable<CertificateDto>> GetCertificatesByCourseAsync(Guid courseId)
        {
            var certificates = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .Where(c => c.CourseId == courseId && !c.IsDeleted)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            return certificates.Select(MapToCertificateDto);
        }

        public async Task<CertificateDto> GenerateCertificateAsync(Guid userId, Guid courseId)
        {
            // Check if user exists
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            // Check if course exists
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {courseId} not found");

            // Check if user has completed the course
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId && !e.IsDeleted);

            if (enrollment == null)
                throw new InvalidOperationException("User is not enrolled in this course");

            if (enrollment.Status != "Completed")
                throw new InvalidOperationException("User has not completed this course");

            // Check if certificate already exists
            var existingCertificate = await _context.Certificates
                .FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == courseId && !c.IsDeleted);

            if (existingCertificate != null)
                return MapToCertificateDto(existingCertificate);

            // Get the default certificate template for the course
            var template = await _context.CertificateTemplates
                .FirstOrDefaultAsync(t => t.CourseId == courseId && t.IsDefault && !t.IsDeleted);

            if (template == null)
                throw new InvalidOperationException("No default certificate template found for this course");

            var certificate = new Certificate
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CourseId = courseId,
                TemplateId = template.Id,
                CertificateNumber = GenerateCertificateNumber(),
                IssueDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddYears(1), // Default 1 year validity
                IsValid = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Certificates.Add(certificate);
            await _context.SaveChangesAsync();

            return await GetCertificateByIdInternalAsync(certificate.Id);
        }

        public async Task<CertificateDto> UpdateCertificateAsync(Guid id, UpdateCertificateRequest request)
        {
            var certificate = await _context.Certificates.FindAsync(id);
            if (certificate == null)
                throw new KeyNotFoundException($"Certificate with ID {id} not found");

            certificate.ExpiryDate = request.ExpiryDate ?? certificate.ExpiryDate;
            certificate.IsValid = request.IsValid ?? certificate.IsValid;
            certificate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetCertificateByIdInternalAsync(id);
        }

        public async Task<bool> DeleteCertificateAsync(Guid id)
        {
            var certificate = await _context.Certificates.FindAsync(id);
            if (certificate == null)
                throw new KeyNotFoundException($"Certificate with ID {id} not found");

            certificate.IsDeleted = true;
            certificate.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> VerifyCertificateAsync(VerifyCertificateRequest request)
        {
            var certificate = await _context.Certificates
                .FirstOrDefaultAsync(c => c.CertificateNumber == request.CertificateNumber && !c.IsDeleted);

            if (certificate == null)
                return false;

            return certificate.IsValid && certificate.ExpiryDate > DateTime.UtcNow;
        }

        public async Task<IEnumerable<CertificateTemplateDto>> GetAllCertificateTemplatesAsync()
        {
            var templates = await _context.CertificateTemplates
                .Include(t => t.Course)
                .Include(t => t.Fields.Where(f => !f.IsDeleted))
                .Where(t => !t.IsDeleted)
                .ToListAsync();

            return templates.Select(MapToCertificateTemplateDto);
        }

        public async Task<CertificateTemplateDto> GetCertificateTemplateByIdAsync(Guid id)
        {
            var template = await _context.CertificateTemplates
                .Include(t => t.Course)
                .Include(t => t.Fields.Where(f => !f.IsDeleted))
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

            if (template == null)
                throw new KeyNotFoundException($"Certificate template with ID {id} not found");

            return MapToCertificateTemplateDto(template);
        }

        public async Task<CertificateTemplateDto> CreateCertificateTemplateAsync(CreateCertificateTemplateRequest request)
        {
            // Check if course exists
            var course = await _context.Courses.FindAsync(request.CourseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {request.CourseId} not found");

            var template = new CertificateTemplate
            {
                Id = Guid.NewGuid(),
                CourseId = request.CourseId,
                Name = request.Name,
                Description = request.Description,
                TemplateUrl = request.TemplateUrl,
                IsDefault = request.IsDefault ?? false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.CertificateTemplates.Add(template);
            await _context.SaveChangesAsync();

            return await GetCertificateTemplateByIdAsync(template.Id);
        }

        public async Task<CertificateTemplateDto> UpdateCertificateTemplateAsync(Guid id, UpdateCertificateTemplateRequest request)
        {
            var template = await _context.CertificateTemplates.FindAsync(id);
            if (template == null)
                throw new KeyNotFoundException($"Certificate template with ID {id} not found");

            template.Name = request.Name ?? template.Name;
            template.Description = request.Description ?? template.Description;
            template.TemplateUrl = request.TemplateUrl ?? template.TemplateUrl;
            template.IsDefault = request.IsDefault ?? template.IsDefault;
            template.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetCertificateTemplateByIdAsync(id);
        }

        public async Task<bool> DeleteCertificateTemplateAsync(Guid id)
        {
            var template = await _context.CertificateTemplates.FindAsync(id);
            if (template == null)
                throw new KeyNotFoundException($"Certificate template with ID {id} not found");

            template.IsDeleted = true;
            template.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<CertificateFieldDto> AddCertificateFieldAsync(CreateCertificateFieldRequest request, Guid templateId)
        {
            // Check if template exists
            var template = await _context.CertificateTemplates.FindAsync(templateId);
            if (template == null)
                throw new KeyNotFoundException($"Certificate template with ID {templateId} not found");

            var field = new CertificateField
            {
                Id = Guid.NewGuid(),
                TemplateId = templateId,
                FieldName = request.Name,
                FieldType = request.Type,
                PositionX = request.PositionX,
                PositionY = request.PositionY,
                FontSize = request.FontSize,
                FontFamily = request.FontFamily,
                IsRequired = request.IsRequired,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.CertificateFields.Add(field);
            await _context.SaveChangesAsync();

            return MapToCertificateFieldDto(field);
        }

        public async Task<bool> RemoveCertificateFieldAsync(Guid fieldId)
        {
            var field = await _context.CertificateFields.FindAsync(fieldId);
            if (field == null)
                throw new KeyNotFoundException($"Certificate field with ID {fieldId} not found");

            field.IsDeleted = true;
            field.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<CertificateStatsDto> GetCertificateStatsAsync()
        {
            var certificates = await _context.Certificates
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var templates = await _context.CertificateTemplates
                .Where(t => !t.IsDeleted)
                .ToListAsync();

            return new CertificateStatsDto
            {
                TotalCertificates = certificates.Count,
                ValidCertificates = certificates.Count(c => c.IsValid && c.ExpiryDate > DateTime.UtcNow),
                ExpiredCertificates = certificates.Count(c => c.ExpiryDate <= DateTime.UtcNow),
                TotalTemplates = templates.Count
            };
        }

        // Interface method implementations with correct names
        public async Task<List<CertificateDto>> GetCertificatesAsync()
        {
            var certificates = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            return certificates.Select(MapToCertificateDto).ToList();
        }

        public async Task<CertificateDto?> GetCertificateByIdAsync(Guid id)
        {
            var certificate = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .ThenInclude(t => t.Fields.Where(f => !f.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (certificate == null)
                throw new KeyNotFoundException($"Certificate with ID {id} not found");

            return MapToCertificateDto(certificate);
        }

        public async Task<CertificateDto> GenerateCertificateAsync(CreateCertificateRequest request)
        {
            return await GenerateCertificateAsync(request.UserId, request.CourseId);
        }

        public async Task<List<CertificateDto>> GetUserCertificatesAsync(Guid userId)
        {
            return (await GetCertificatesByUserAsync(userId)).ToList();
        }

        public async Task<List<CertificateDto>> GetCourseCertificatesAsync(Guid courseId)
        {
            return (await GetCertificatesByCourseAsync(courseId)).ToList();
        }

        public async Task<CertificateDto?> GetUserCertificateForCourseAsync(Guid userId, Guid courseId)
        {
            var certificate = await _context.Certificates
                .Include(c => c.User)
                .Include(c => c.Course)
                .Include(c => c.Template)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == courseId && !c.IsDeleted);

            return certificate == null ? null : MapToCertificateDto(certificate);
        }

        public async Task<CertificateTemplateDto> CreateTemplateAsync(CreateCertificateTemplateRequest request)
        {
            return await CreateCertificateTemplateAsync(request);
        }

        public async Task<CertificateTemplateDto?> UpdateTemplateAsync(Guid id, UpdateCertificateTemplateRequest request)
        {
            return await UpdateCertificateTemplateAsync(id, request);
        }

        public async Task<bool> DeleteTemplateAsync(Guid id)
        {
            return await DeleteCertificateTemplateAsync(id);
        }

        public async Task<List<CertificateTemplateDto>> GetTemplatesAsync()
        {
            return (await GetAllCertificateTemplatesAsync()).ToList();
        }

        public async Task<CertificateTemplateDto?> GetTemplateByIdAsync(Guid id)
        {
            return await GetCertificateTemplateByIdAsync(id);
        }

        public async Task<CertificateFieldDto> CreateTemplateFieldAsync(CreateCertificateFieldRequest request, Guid templateId)
        {
            return await AddCertificateFieldAsync(request, templateId);
        }

        public async Task<CertificateFieldDto?> UpdateTemplateFieldAsync(Guid id, CreateCertificateFieldRequest request)
        {
            // This method doesn't exist in the current implementation, so we'll create a basic one
            var field = await _context.CertificateFields.FindAsync(id);
            if (field == null)
                throw new KeyNotFoundException($"Certificate field with ID {id} not found");

            field.FieldName = request.Name;
            field.FieldType = request.Type;
            field.PositionX = request.PositionX;
            field.PositionY = request.PositionY;
            field.FontSize = request.FontSize;
            field.FontFamily = request.FontFamily;
            field.IsRequired = request.IsRequired;
            field.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToCertificateFieldDto(field);
        }

        public async Task<bool> DeleteTemplateFieldAsync(Guid id)
        {
            return await RemoveCertificateFieldAsync(id);
        }

        public async Task<List<CertificateFieldDto>> GetTemplateFieldsAsync(Guid templateId)
        {
            var fields = await _context.CertificateFields
                .Where(f => f.TemplateId == templateId && !f.IsDeleted)
                .ToListAsync();

            return fields.Select(MapToCertificateFieldDto).ToList();
        }

        public async Task<string?> GenerateCertificatePdfAsync(Guid certificateId)
        {
            // This is a placeholder implementation
            // In a real implementation, you would generate a PDF and return the file path or URL
            var certificate = await GetCertificateByIdInternalAsync(certificateId);
            if (certificate == null)
                return null;

            // Return a mock PDF path
            return $"/certificates/{certificate.CertificateNumber}.pdf";
        }

        private string GenerateCertificateNumber()
        {
            var random = new Random();
            return $"CERT-{DateTime.UtcNow:yyyyMMdd}-{random.Next(100000, 999999)}";
        }

        private CertificateDto MapToCertificateDto(Certificate certificate)
        {
            return new CertificateDto
            {
                Id = certificate.Id,
                UserId = certificate.UserId,
                CourseId = certificate.CourseId,
                TemplateId = certificate.TemplateId,
                CertificateNumber = certificate.CertificateNumber,
                IssueDate = certificate.IssueDate,
                ExpiryDate = certificate.ExpiryDate,
                IsValid = certificate.IsValid,
                CreatedAt = certificate.CreatedAt,
                UpdatedAt = certificate.UpdatedAt,
                UserName = $"{certificate.User?.FirstName} {certificate.User?.LastName}",
                CourseTitle = certificate.Course?.Title,
                TemplateName = certificate.Template?.Name
            };
        }

        private CertificateTemplateDto MapToCertificateTemplateDto(CertificateTemplate template)
        {
            return new CertificateTemplateDto
            {
                Id = template.Id,
                CourseId = template.CourseId,
                Name = template.Name,
                Description = template.Description,
                TemplateUrl = template.TemplateUrl,
                IsDefault = template.IsDefault,
                CreatedAt = template.CreatedAt,
                UpdatedAt = template.UpdatedAt,
                CourseTitle = template.Course?.Title,
                Fields = template.Fields?.Select(MapToCertificateFieldDto).ToList() ?? new List<CertificateFieldDto>()
            };
        }

        private CertificateFieldDto MapToCertificateFieldDto(CertificateField field)
        {
            return new CertificateFieldDto
            {
                Id = field.Id,
                TemplateId = field.TemplateId,
                FieldName = field.FieldName,
                FieldType = field.FieldType,
                PositionX = field.PositionX,
                PositionY = field.PositionY,
                FontSize = field.FontSize,
                FontFamily = field.FontFamily,
                IsRequired = field.IsRequired,
                CreatedAt = field.CreatedAt,
                UpdatedAt = field.UpdatedAt
            };
        }
    }
}