using System;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> SignupAsync(SignupRequest request);
        Task<bool> LogoutAsync();
        Task<UserDto> GetCurrentUserAsync(Guid userId);
        Task<bool> IsAuthenticatedAsync(Guid userId);
        Task<bool> IsAdminAsync(Guid userId);
        Task<bool> IsStudentAsync(Guid userId);
    }
}