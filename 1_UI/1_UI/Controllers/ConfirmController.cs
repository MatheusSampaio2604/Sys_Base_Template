using Microsoft.AspNetCore.Mvc;

namespace _1_UI.Controllers
{
    [Route("[Controller]")]
    public class ConfirmController : Controller
    {
        [HttpGet("load")]
        public IActionResult Load(string title, string message, string actionJs)
        {
            return ViewComponent("ConfirmDialog", new
            {
                title,
                message,
                confirmActionJs = actionJs
            });
        }
    }

}
