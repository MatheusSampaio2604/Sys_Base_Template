using Microsoft.AspNetCore.Mvc;
using _1_UI.Models;
//using _1_UI.Services.Interface;

namespace _1_UI.ViewComponents
{
    public class HealthCheckViewComponent : ViewComponent
    {
        //private readonly IMultiServerStatusService _service;
        public HealthCheckViewComponent(/*IMultiServerStatusService service*/)
        {
            //_service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            //var list = await _service.GetServersStatusAsync();

            return View("Default", new HealthCheckViewModel
            {
                Servers = /*list*/ []
            });
        }
    }
}
