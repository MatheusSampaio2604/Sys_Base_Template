using Microsoft.AspNetCore.Mvc;

namespace _1_UI.ViewComponents
{
    public class CardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string titulo, string conteudo)
        {
            ViewData["CardTitle"] = titulo;
            ViewData["CardContent"] = conteudo;
            return View();
        }
    }

}
