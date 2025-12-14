using System;
using System.ComponentModel.DataAnnotations;

namespace ELearn.Api.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool? IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class CreateNotificationRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "info";

        [Required]
        public Guid UserId { get; set; }
    }

    public class UpdateNotificationRequest
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class NotificationStatsDto
    {
        public int TotalNotifications { get; set; }
        public int UnreadNotifications { get; set; }
        public int ReadNotifications { get; set; }
        public int InfoNotifications { get; set; }
        public int WarningNotifications { get; set; }
        public int ErrorNotifications { get; set; }
        public int SuccessNotifications { get; set; }
    }

    public class BulkNotificationRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "info";

        public List<Guid> UserIds { get; set; } = new List<Guid>();
        public bool SendToAll { get; set; } = false;
    }
}