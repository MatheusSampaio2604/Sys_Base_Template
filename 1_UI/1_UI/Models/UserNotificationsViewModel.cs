namespace _1_UI.Models
{
    public class UserNotificationsViewModel
    {
        public int UnreadCount { get; set; }
        public bool HighPriority { get; set; }
        public List<NotificationViewModel> UnreadNotifications { get; set; } = [];


    }

    public class NotificationViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public bool IsRead { get; set; }
        public int Priority { get; set; }
        public string Message { get; set; } = "";

    }
}
