using Microsoft.AspNetCore.Mvc;
using _1_UI.Models;

namespace _1_UI.ViewComponents
{
    public class ModalViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            string title,
            string bodyHtml,
            string? primaryButtonText = null,
            string? primaryButtonAction = null,
            string? secondaryButtonText = null,
            string? secondaryButtonAction = null)
        {

            var vm = new ModalViewModel
            {
                Title = title,
                BodyHtml = bodyHtml,
                PrimaryButtonText = primaryButtonText,
                PrimaryButtonAction = primaryButtonAction,
                SecondaryButtonText = secondaryButtonText,
                SecondaryButtonAction = secondaryButtonAction,

                HasAction = !string.IsNullOrEmpty(primaryButtonText) ||
                        !string.IsNullOrEmpty(primaryButtonAction) ||
                        !string.IsNullOrEmpty(secondaryButtonText) ||
                        !string.IsNullOrEmpty(secondaryButtonAction)
            };

            return View(vm);
        }
    }

}
