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
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllEnrollments()
        {
            try
            {
            var isAdmin = User.IsInRole("admin");
                if (!isAdmin)
                {
                    return Forbid();
                }

                var enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
                return Ok(new { success = true, data = enrollments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetEnrollmentById(Guid id)
        {
            try
            {
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                // Check if user can access this enrollment
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                return Ok(new { success = true, data = enrollment });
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
        [Authorize]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                
                // Students can only enroll themselves - no UserId in request, use current user

                var enrollment = await _enrollmentService.CreateEnrollmentAsync(request, currentUserId);
                return Ok(new { success = true, data = enrollment });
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

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateEnrollment(Guid id, [FromBody] UpdateEnrollmentRequest request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var updatedEnrollment = await _enrollmentService.UpdateEnrollmentAsync(id, request);
                return Ok(new { success = true, data = updatedEnrollment });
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
        [Authorize]
        public async Task<IActionResult> DeleteEnrollment(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                await _enrollmentService.DeleteEnrollmentAsync(id);
                return Ok(new { success = true, message = "Enrollment deleted successfully" });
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
        public async Task<IActionResult> GetEnrollmentsByUser(Guid userId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                if (userId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var enrollments = await _enrollmentService.GetEnrollmentsByUserAsync(userId);
                return Ok(new { success = true, data = enrollments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("course/{courseId}")]
        [Authorize]
        public async Task<IActionResult> GetEnrollmentsByCourse(Guid courseId)
        {
            try
            {
            var isAdmin = User.IsInRole("admin");
            var isInstructor = User.IsInRole("instructor");

                if (!isAdmin && !isInstructor)
                {
                    return Forbid();
                }

                var enrollments = await _enrollmentService.GetEnrollmentsByCourseAsync(courseId);
                return Ok(new { success = true, data = enrollments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}/progress")]
        [Authorize]
        public async Task<IActionResult> UpdateLessonProgress(Guid id, [FromBody] UpdateLessonProgressRequest request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var progress = await _enrollmentService.UpdateLessonProgressAsync(id, request.LessonId, request);
                return Ok(new { success = true, data = progress });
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

        [HttpGet("{id}/progress")]
        [Authorize]
        public async Task<IActionResult> GetEnrollmentProgress(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var progress = await _enrollmentService.GetCourseProgressAsync(currentUserId, enrollment.CourseId);
                return Ok(new { success = true, data = progress });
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

        [HttpPost("{id}/complete")]
        [Authorize]
        public async Task<IActionResult> CompleteCourse(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var result = await _enrollmentService.CompleteCourseAsync(currentUserId, enrollment.CourseId);
                return Ok(new { success = true, data = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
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

        [HttpGet("{id}/stats")]
        [Authorize]
        public async Task<IActionResult> GetEnrollmentStats(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");

                // Get the enrollment to check ownership
                var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
                
                if (enrollment.UserId != currentUserId && !isAdmin)
                {
                    return Forbid();
                }

                var stats = await _enrollmentService.GetEnrollmentStatsAsync();
                return Ok(new { success = true, data = stats });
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