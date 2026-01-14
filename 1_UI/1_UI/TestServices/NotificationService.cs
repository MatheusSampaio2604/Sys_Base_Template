using _1_UI.Services.Interface;
using _1_UI.ViewComponents;
using _1_UI.Models;

namespace _1_UI.Services
{
    public class NotificationService : INotificationService
    {
        public static List<NotificationViewModel> userNotificationVms = [];

        public NotificationService()
        {
            userNotificationVms = [
                new () { Id = 1, UserId = 10, IsRead = true, Priority = 4, Message = "Notificação 1" },
                new () { Id = 2, UserId = 10, IsRead = false, Priority = 1, Message = "Notificação 2" },
                new () { Id = 3, UserId = 10, IsRead = false, Priority = 2, Message = "Notificação 3" },
                new () { Id = 4, UserId = 10, IsRead = false, Priority = 3, Message = "Notificação 4" },
                new () { Id = 5, UserId = 10, IsRead = false, Priority = 4, Message = "Notificação 5" },
                new () { Id = 6, UserId = 10, IsRead = false, Priority = 5, Message = "Notificação 6" }
            ];
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var n = userNotificationVms.FirstOrDefault(x => x.Id == notificationId);
            if (n != null)
                n.IsRead = true;

            await Task.CompletedTask;
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var list = userNotificationVms.Where(x => x.UserId == userId);
            foreach (var n in list)
                n.IsRead = true;

            await Task.CompletedTask;
        }

        public async Task<List<NotificationViewModel>> GetUserNotificationsAsync(int userId)
        {
            return [.. userNotificationVms.Where(x => x.UserId == userId)];
        }
    }
}
