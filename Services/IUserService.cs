using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<UserDto> CreateUserAsync(CreateUserRequest request);
        Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(Guid id);
        Task<UserDto?> UpdateUserRoleAsync(Guid id, string role);
        Task<UserDto?> UpdateUserAvatarAsync(Guid id, string avatarUrl);
        Task<List<CourseEnrollmentDto>> GetUserEnrollmentsAsync(Guid userId);
        Task<List<CertificateDto>> GetUserCertificatesAsync(Guid userId);
        Task<List<NotificationDto>> GetUserNotificationsAsync(Guid userId);
        Task<int> GetUnreadNotificationCountAsync(Guid userId);
        Task<UserStatsDto> GetUserStatsAsync(Guid userId);
    }
}