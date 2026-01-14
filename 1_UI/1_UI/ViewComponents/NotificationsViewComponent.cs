using Microsoft.AspNetCore.Mvc;
using System.Net;
using _1_UI.Models;
//using _1_UI.Services.Interface;

namespace _1_UI.ViewComponents
{
    public class NotificationsViewComponent : ViewComponent
    {
        //private readonly INotificationService _service;

        public NotificationsViewComponent(/*INotificationService service*/)
        {
            //_service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync(int userId)
        {
            //var notifications = await _service.GetUserNotificationsAsync(userId);

            // 👇 Regra de negócio dentro do ViewComponent:
            //var unread = notifications.Where(n => !n.IsRead).ToList();

            var viewModel = new UserNotificationsViewModel
            {
                UnreadCount = /*unread.Count*/ 0,
                HighPriority = /*unread.Any(n => n.Priority >= 4)*/ false,
                UnreadNotifications = /*unread*/ []
            };

            return View(viewModel);
        }
    }


}
