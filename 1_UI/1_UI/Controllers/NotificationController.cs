using Microsoft.AspNetCore.Mvc;
using _1_UI.Services.Interface;

namespace _1_UI.Controllers
{
    [Route("[Controller]")]
    public class NotificationController : Controller
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service)
        {
            _service = service;
        }

        [HttpPost("mark-read/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _service.MarkAsReadAsync(id);
            return Ok();
        }

        [HttpPost("mark-all/{userId}")]
        public async Task<IActionResult> MarkAll(int userId)
        {
            await _service.MarkAllAsReadAsync(userId);
            return Ok();
        }

        [HttpGet("/Component/UserNotifications")]
        public async Task<IActionResult> Reload(int userId)
        {
            return ViewComponent("Notifications", new { userId });
        }
    }
}
