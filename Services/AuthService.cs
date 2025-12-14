using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ELearn.Api.Data;
using ELearn.Api.DTOs;
using ELearn.Api.Helpers;
using ELearn.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ELearn.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "student", "instructor", "admin"
        };

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !VerifyPassword(request.Password, user.Password))
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("Account is deactivated");
            }

            var token = GenerateJwtToken(user);
            var userDto = MapToUserDto(user);

            return new AuthResponse
            {
                Token = token,
                User = userDto
            };
        }

        public async Task<AuthResponse> SignupAsync(SignupRequest request)
        {
            Console.WriteLine($"[Signup] Received role: '{request.Role}'");
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            var normalizedRole = (request.Role ?? "student").Trim().ToLowerInvariant();
            Console.WriteLine($"[Signup] Normalized role: '{normalizedRole}'");
            if (!AllowedRoles.Contains(normalizedRole))
            {
                throw new ArgumentException("Invalid role. Allowed: student, instructor, admin");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = HashPassword(request.Password),
                Role = normalizedRole,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            var userDto = MapToUserDto(user);

            return new AuthResponse
            {
                Token = token,
                User = userDto
            };
        }

        public async Task<bool> LogoutAsync()
        {
            return true;
        }

        public async Task<UserDto> GetCurrentUserAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            return MapToUserDto(user);
        }

        public async Task<bool> IsAuthenticatedAsync(Guid userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId && u.IsActive);
        }

        public async Task<bool> IsAdminAsync(Guid userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId && u.Role == "admin" && u.IsActive);
        }

        public async Task<bool> IsStudentAsync(Guid userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId && u.Role == "student" && u.IsActive);
        }

        private string GenerateJwtToken(User user)
        {
            return JwtHelper.GenerateToken(_configuration, user.Id, user.Email, user.Role);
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

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}