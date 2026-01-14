using Microsoft.AspNetCore.Mvc;

namespace _1_UI.ViewComponents
{
    public class SideMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
