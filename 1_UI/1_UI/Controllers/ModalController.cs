using Microsoft.AspNetCore.Mvc;

namespace _1_UI.Controllers
{
    [Route("[Controller]")]
    public class ModalController : Controller
    {
        [HttpGet("load")]
        public IActionResult Load(string title, string content, string? primaryText, string? primaryAction, string? secondaryText, string? secondaryAction)
        {
            return ViewComponent("Modal", new
            {
                title = title,
                bodyHtml = content,
                primaryButtonText = primaryText,
                primaryButtonAction = primaryAction,
                secondaryButtonText = secondaryText,
                secondaryButtonAction = secondaryAction
            });
        }
    }
}
