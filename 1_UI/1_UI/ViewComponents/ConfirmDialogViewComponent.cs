using Microsoft.AspNetCore.Mvc;
using _1_UI.Models;

namespace _1_UI.ViewComponents
{
    public class ConfirmDialogViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string title, string message, string confirmActionJs)
        {
            return View(new ConfirmDialogViewModel
            {
                Title = title,
                Message = message,
                ConfirmActionJs = confirmActionJs
            });
        }
    }

}
