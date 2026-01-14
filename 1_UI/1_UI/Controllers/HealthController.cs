using Microsoft.AspNetCore.Mvc;

namespace _1_UI.Controllers
{
    [Route("[Controller]")]
    public class HealthController : Controller
    {
        [Route("status/multi")]
        public IActionResult Get()
        {
            return ViewComponent("Health");
        }
    }
}
