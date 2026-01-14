using _1_UI.Models;
using Microsoft.AspNetCore.Mvc;


namespace _1_UI.ViewComponents
{
    public class AlertViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(AlertViewModel model)
        {
            return View("Default", model);
        }
    }
}
