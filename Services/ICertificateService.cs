using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface ICertificateService
    {
        Task<List<CertificateDto>> GetCertificatesAsync();
        Task<CertificateDto?> GetCertificateByIdAsync(Guid id);
        Task<CertificateDto> GenerateCertificateAsync(CreateCertificateRequest request);
        Task<bool> DeleteCertificateAsync(Guid id);
        Task<List<CertificateDto>> GetUserCertificatesAsync(Guid userId);
        Task<List<CertificateDto>> GetCourseCertificatesAsync(Guid courseId);
        Task<CertificateDto?> GetUserCertificateForCourseAsync(Guid userId, Guid courseId);
        Task<bool> VerifyCertificateAsync(VerifyCertificateRequest request);
        Task<CertificateTemplateDto> CreateTemplateAsync(CreateCertificateTemplateRequest request);
        Task<CertificateTemplateDto?> UpdateTemplateAsync(Guid id, UpdateCertificateTemplateRequest request);
        Task<bool> DeleteTemplateAsync(Guid id);
        Task<List<CertificateTemplateDto>> GetTemplatesAsync();
        Task<CertificateTemplateDto?> GetTemplateByIdAsync(Guid id);
        Task<CertificateFieldDto> CreateTemplateFieldAsync(CreateCertificateFieldRequest request, Guid templateId);
        Task<CertificateFieldDto?> UpdateTemplateFieldAsync(Guid id, CreateCertificateFieldRequest request);
        Task<bool> DeleteTemplateFieldAsync(Guid id);
        Task<List<CertificateFieldDto>> GetTemplateFieldsAsync(Guid templateId);
        Task<CertificateStatsDto> GetCertificateStatsAsync();
        Task<string?> GenerateCertificatePdfAsync(Guid certificateId);
    }
}