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
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var user = await _userService.GetUserByIdAsync(id);
                return Ok(new { success = true, data = user });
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
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var user = await _userService.UpdateUserAsync(id, request);
                return Ok(new { success = true, data = user });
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
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                await _userService.DeleteUserAsync(id);
                return Ok(new { success = true, message = "User deleted successfully" });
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

        [HttpPut("{id}/role")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateUserRole(Guid id, [FromBody] string role)
        {
            try
            {
                var user = await _userService.UpdateUserRoleAsync(id, role);
                return Ok(new { success = true, data = user });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("{id}/avatar")]
        [Authorize]
        public async Task<IActionResult> UpdateUserAvatar(Guid id, [FromBody] string avatarUrl)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var user = await _userService.UpdateUserAvatarAsync(id, avatarUrl);
                return Ok(new { success = true, data = user });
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

        [HttpGet("{id}/enrollments")]
        [Authorize]
        public async Task<IActionResult> GetUserEnrollments(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var enrollments = await _userService.GetUserEnrollmentsAsync(id);
                return Ok(new { success = true, data = enrollments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}/certificates")]
        [Authorize]
        public async Task<IActionResult> GetUserCertificates(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var certificates = await _userService.GetUserCertificatesAsync(id);
                return Ok(new { success = true, data = certificates });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}/notifications")]
        [Authorize]
        public async Task<IActionResult> GetUserNotifications(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var notifications = await _userService.GetUserNotificationsAsync(id);
                return Ok(new { success = true, data = notifications });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}/stats")]
        [Authorize]
        public async Task<IActionResult> GetUserStats(Guid id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var isAdmin = User.IsInRole("Admin");
                
                if (currentUserId != id && !isAdmin)
                {
                    return Forbid();
                }

                var stats = await _userService.GetUserStatsAsync(id);
                return Ok(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                var user = await _userService.GetUserByIdAsync(userId);
                return Ok(new { success = true, data = user });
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

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var user = await _userService.UpdateUserAsync(userId, request);
                return Ok(new { success = true, data = user });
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