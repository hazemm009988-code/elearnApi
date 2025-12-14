using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearn.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;

        public CertificatesController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllCertificates()
        {
            try
            {
            var isAdmin = User.IsInRole("admin");
                if (!isAdmin)
                {
                    return Forbid();
                }

                var certificates = await _certificateService.GetCertificatesAsync();
                return Ok(new { success = true, data = certificates });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetCertificateById(Guid id)
        {
            try
            {
                var certificate = await _certificateService.GetCertificateByIdAsync(id);
                
                // Check if user can access this certificate
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (certificate.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                return Ok(new { success = true, data = certificate });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> CreateCertificate([FromBody] CreateCertificateRequest request)
        {
            try
            {
                var certificate = await _certificateService.GenerateCertificateAsync(request);
                return Ok(new { success = true, data = certificate });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> DeleteCertificate(Guid id)
        {
            try
            {
                await _certificateService.DeleteCertificateAsync(id);
                return Ok(new { success = true, message = "Certificate deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserCertificates(Guid userId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                if (userId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var certificates = await _certificateService.GetUserCertificatesAsync(userId);
                return Ok(new { success = true, data = certificates });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("course/{courseId}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> GetCourseCertificates(Guid courseId)
        {
            try
            {
                var certificates = await _certificateService.GetCourseCertificatesAsync(courseId);
                return Ok(new { success = true, data = certificates });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("generate")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> GenerateCertificate([FromBody] CreateCertificateRequest request)
        {
            try
            {
                var certificate = await _certificateService.GenerateCertificateAsync(request);
                return Ok(new { success = true, data = certificate });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("verify")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCertificate([FromBody] VerifyCertificateRequest request)
        {
            try
            {
                var isValid = await _certificateService.VerifyCertificateAsync(request);
                return Ok(new { success = true, data = new { isValid } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("verify/{certificateNumber}")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCertificateByNumber(string certificateNumber, [FromQuery] string verificationCode)
        {
            try
            {
                var request = new VerifyCertificateRequest 
                { 
                    CertificateNumber = certificateNumber, 
                    VerificationCode = verificationCode 
                };
                var isValid = await _certificateService.VerifyCertificateAsync(request);
                return Ok(new { success = true, data = new { isValid } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("templates")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> GetAllTemplates()
        {
            try
            {
                var templates = await _certificateService.GetTemplatesAsync();
                return Ok(new { success = true, data = templates });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("templates/{id}")]
        [Authorize(Roles = "admin,instructor")]
        public async Task<IActionResult> GetTemplateById(Guid id)
        {
            try
            {
                var template = await _certificateService.GetTemplateByIdAsync(id);
                return Ok(new { success = true, data = template });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("templates")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateTemplate([FromBody] CreateCertificateTemplateRequest request)
        {
            try
            {
                var template = await _certificateService.CreateTemplateAsync(request);
                return Ok(new { success = true, data = template });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("templates/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] UpdateCertificateTemplateRequest request)
        {
            try
            {
                var template = await _certificateService.UpdateTemplateAsync(id, request);
                return Ok(new { success = true, data = template });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("templates/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteTemplate(Guid id)
        {
            try
            {
                await _certificateService.DeleteTemplateAsync(id);
                return Ok(new { success = true, message = "Template deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("stats")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetCertificateStats()
        {
            try
            {
                var stats = await _certificateService.GetCertificateStatsAsync();
                return Ok(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID");
            }
            return userId;
        }
    }
}