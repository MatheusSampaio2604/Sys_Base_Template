using Microsoft.AspNetCore.Mvc;

namespace _1_UI.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
