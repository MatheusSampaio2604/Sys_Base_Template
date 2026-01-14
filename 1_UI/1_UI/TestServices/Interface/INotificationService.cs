using _1_UI.Models;

namespace _1_UI.Services.Interface
{
    public interface INotificationService
    {
        static List<NotificationViewModel> Notifications { get; set; } = [];

        Task<List<NotificationViewModel>> GetUserNotificationsAsync(int userId);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadAsync(int userId);

    }
}
