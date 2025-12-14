using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ELearn.Api.DTOs;
using ELearn.Api.Models;
using ELearn.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ELearn.Api.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "student", "instructor", "admin"
        };

        public UserService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Where(u => !u.IsDeleted)
                .ToListAsync();

            return users.Select(MapToUserDto).ToList();
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

            return user == null ? null : MapToUserDto(user);
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);

            return user == null ? null : MapToUserDto(user);
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
        {
            // Check if email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            var normalizedRole = (request.Role ?? "student").Trim().ToLowerInvariant();
            if (!AllowedRoles.Contains(normalizedRole))
                throw new ArgumentException("Invalid role. Allowed: student, instructor, admin");

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = normalizedRole,
                Avatar = request.AvatarUrl,
                Bio = null,
                DateOfBirth = null,
                PhoneNumber = null,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return null;

            // Check if email is being changed and if it's already taken
            if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);
                if (existingUser != null)
                    throw new InvalidOperationException("Email is already taken");
            }

            user.FirstName = request.FirstName ?? user.FirstName;
            user.LastName = request.LastName ?? user.LastName;
            user.Email = request.Email ?? user.Email;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<UserDto?> UpdateUserRoleAsync(Guid id, string role)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return null;

            var normalizedRole = (role ?? "student").Trim().ToLowerInvariant();
            if (!AllowedRoles.Contains(normalizedRole))
                throw new ArgumentException("Invalid role. Allowed: student, instructor, admin");

            user.Role = normalizedRole;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<UserDto?> UpdateUserAvatarAsync(Guid id, string avatarUrl)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return null;

            user.Avatar = avatarUrl;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return MapToUserDto(user);
        }

        public async Task<List<CourseEnrollmentDto>> GetUserEnrollmentsAsync(Guid userId)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.User)
                .Where(e => e.UserId == userId && !e.IsDeleted)
                .ToListAsync();

            return enrollments.Select(MapToCourseEnrollmentDto).ToList();
        }

        public async Task<List<CertificateDto>> GetUserCertificatesAsync(Guid userId)
        {
            var certificates = await _context.Certificates
                .Include(c => c.Course)
                .Include(c => c.User)
                .Where(c => c.UserId == userId && !c.IsDeleted)
                .ToListAsync();

            return certificates.Select(MapToCertificateDto).ToList();
        }

        public async Task<List<NotificationDto>> GetUserNotificationsAsync(Guid userId)
        {
            var notifications = await _context.Notifications
                .Include(n => n.User)
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return notifications.Select(MapToNotificationDto).ToList();
        }

        public async Task<int> GetUnreadNotificationCountAsync(Guid userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead && !n.IsDeleted);
        }

        public async Task<UserStatsDto> GetUserStatsAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            var enrollmentCount = await _context.Enrollments.CountAsync(e => e.UserId == userId && !e.IsDeleted);
            var completedCourses = await _context.Enrollments.CountAsync(e => e.UserId == userId && e.Status == "Completed" && !e.IsDeleted);
            var certificateCount = await _context.Certificates.CountAsync(c => c.UserId == userId && !c.IsDeleted);

            return new UserStatsDto
            {
                UserId = userId,
                EnrollmentCount = enrollmentCount,
                CompletedCourses = completedCourses,
                CertificateCount = certificateCount
            };
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value 
                ?? _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Invalid user ID");
            }
            return userId;
        }

        private UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                RoleId = GetRoleId(user.Role),
                RoleName = user.Role,
                AvatarUrl = user.Avatar,
                Bio = user.Bio,
                DateOfBirth = user.DateOfBirth,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        private Guid GetRoleId(string role)
        {
            // Simple role to GUID mapping - in a real app, this would come from a database
            return role?.ToLower() switch
            {
                "admin" => Guid.Parse("00000000-0000-0000-0000-000000000001"),
                "instructor" => Guid.Parse("00000000-0000-0000-0000-000000000002"),
                "student" => Guid.Parse("00000000-0000-0000-0000-000000000003"),
                _ => Guid.Parse("00000000-0000-0000-0000-000000000003") // Default to student
            };
        }

        private CourseEnrollmentDto MapToCourseEnrollmentDto(Enrollment enrollment)
        {
            return new CourseEnrollmentDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                CourseId = enrollment.CourseId,
                Status = enrollment.Status,
                Progress = enrollment.Progress,
                EnrolledAt = enrollment.EnrolledAt,
                CompletedAt = enrollment.CompletedAt,
                Course = enrollment.Course == null ? null : new CourseDto
                {
                    Id = enrollment.Course.Id,
                    Title = enrollment.Course.Title,
                    Description = enrollment.Course.Description,
                    ThumbnailUrl = enrollment.Course.ThumbnailUrl,
                    CategoryId = enrollment.Course.CategoryId,
                    Difficulty = enrollment.Course.Difficulty,
                    InstructorId = enrollment.Course.InstructorId,
                    IsPublished = enrollment.Course.IsPublished,
                    CreatedAt = enrollment.Course.CreatedAt,
                    UpdatedAt = enrollment.Course.UpdatedAt
                }
            };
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
                Course = certificate.Course == null ? null : new CourseDto
                {
                    Id = certificate.Course.Id,
                    Title = certificate.Course.Title,
                    Description = certificate.Course.Description,
                    ThumbnailUrl = certificate.Course.ThumbnailUrl,
                    CategoryId = certificate.Course.CategoryId,
                    Difficulty = certificate.Course.Difficulty,
                    InstructorId = certificate.Course.InstructorId,
                    IsPublished = certificate.Course.IsPublished,
                    CreatedAt = certificate.Course.CreatedAt,
                    UpdatedAt = certificate.Course.UpdatedAt
                }
            };
        }

        private NotificationDto MapToNotificationDto(Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                UserId = notification.UserId,
                Title = notification.Title,
                Message = notification.Message,
                Type = notification.Type,
                IsRead = notification.IsRead,
                IsDeleted = notification.IsDeleted,
                CreatedAt = notification.CreatedAt,
                UpdatedAt = notification.UpdatedAt
            };
        }
    }
}