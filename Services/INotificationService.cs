using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearn.Api.DTOs;

namespace ELearn.Api.Services
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetNotificationsAsync(Guid userId);
        Task<NotificationDto?> GetNotificationByIdAsync(Guid id, Guid userId);
        Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request);
        Task<NotificationDto?> UpdateNotificationAsync(Guid id, UpdateNotificationRequest request, Guid userId);
        Task<bool> DeleteNotificationAsync(Guid id, Guid userId);
        Task<bool> MarkAsReadAsync(Guid id, Guid userId);
        Task<bool> MarkAllAsReadAsync(Guid userId);
        Task<int> GetUnreadCountAsync(Guid userId);
        Task<NotificationStatsDto> GetNotificationStatsAsync(Guid userId);
        Task<List<NotificationDto>> CreateBulkNotificationsAsync(BulkNotificationRequest request);
        Task<bool> DeleteAllNotificationsAsync(Guid userId);
    }
}