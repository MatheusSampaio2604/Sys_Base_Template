using Microsoft.AspNetCore.Mvc;

namespace _1_UI.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string title)
        {
            ViewData["Title"] = title;
            return View();
        }
    }
}
