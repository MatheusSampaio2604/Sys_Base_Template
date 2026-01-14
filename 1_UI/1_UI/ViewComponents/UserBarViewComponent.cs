using Microsoft.AspNetCore.Mvc;

namespace _1_UI.ViewComponents
{
    public class UserBarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var usuario = "Administrador";
            if (usuario == "Administrador")
                return View("Default", usuario);
            else
                return View("Viewer", usuario);
        }
    }
}
