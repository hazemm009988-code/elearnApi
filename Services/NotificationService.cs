using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ELearn.Api.Data;
using ELearn.Api.DTOs;
using ELearn.Api.Models;

namespace ELearn.Api.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotificationDto>> GetNotificationsAsync(Guid userId)
        {
            var notifications = await _context.Notifications
                .Include(n => n.User)
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return notifications.Select(MapToNotificationDto).ToList();
        }

        public async Task<NotificationDto?> GetNotificationByIdAsync(Guid id, Guid userId)
        {
            var notification = await _context.Notifications
                .Include(n => n.User)
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);

            return notification != null ? MapToNotificationDto(notification) : null;
        }

        public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request)
        {
            // Check if user exists
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {request.UserId} not found");

            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Title = request.Title,
                Message = request.Message,
                Type = request.Type,
                IsRead = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return MapToNotificationDto(notification);
        }

        public async Task<NotificationDto?> UpdateNotificationAsync(Guid id, UpdateNotificationRequest request, Guid userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);
            
            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            notification.Title = request.Title ?? notification.Title;
            notification.Message = request.Message ?? notification.Message;
            notification.Type = request.Type ?? notification.Type;
            notification.IsRead = request.IsRead ?? notification.IsRead;
            notification.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetNotificationByIdAsync(id, userId);
        }

        public async Task<bool> DeleteNotificationAsync(Guid id, Guid userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);
            
            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            notification.IsDeleted = true;
            notification.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MarkAsReadAsync(Guid id, Guid userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);
            
            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MarkAllAsReadAsync(Guid userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                notification.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUnreadCountAsync(Guid userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead && !n.IsDeleted);
        }

        public async Task<NotificationStatsDto> GetNotificationStatsAsync(Guid userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .ToListAsync();

            return new NotificationStatsDto
            {
                TotalNotifications = notifications.Count,
                UnreadNotifications = notifications.Count(n => !n.IsRead),
                ReadNotifications = notifications.Count(n => n.IsRead),
                InfoNotifications = notifications.Count(n => n.Type == "info"),
                WarningNotifications = notifications.Count(n => n.Type == "warning"),
                ErrorNotifications = notifications.Count(n => n.Type == "error"),
                SuccessNotifications = notifications.Count(n => n.Type == "success")
            };
        }

        public async Task<List<NotificationDto>> CreateBulkNotificationsAsync(BulkNotificationRequest request)
        {
            var notifications = new List<Notification>();
            var createdNotifications = new List<Notification>();

            foreach (var userId in request.UserIds)
            {
                // Check if user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    continue; // Skip if user doesn't exist

                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Title = request.Title,
                    Message = request.Message,
                    Type = request.Type,
                    IsRead = false,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                notifications.Add(notification);
                createdNotifications.Add(notification);
            }

            if (notifications.Any())
            {
                _context.Notifications.AddRange(notifications);
                await _context.SaveChangesAsync();
            }

            return createdNotifications.Select(MapToNotificationDto).ToList();
        }

        public async Task<bool> DeleteAllNotificationsAsync(Guid userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsDeleted = true;
                notification.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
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
                ReadAt = notification.ReadAt,
                CreatedAt = notification.CreatedAt,
                UpdatedAt = notification.UpdatedAt,
                UserName = $"{notification.User?.FirstName} {notification.User?.LastName}"
            };
        }
    }
}