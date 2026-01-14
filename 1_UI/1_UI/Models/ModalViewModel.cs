namespace _1_UI.Models
{
    public class ModalViewModel
    {
        public string Title { get; set; } = "";
        public string BodyHtml { get; set; } = "";
        public string? PrimaryButtonText { get; set; }
        public string? SecondaryButtonText { get; set; }
        public string? PrimaryButtonAction { get; set; }
        public string? SecondaryButtonAction { get; set; }
        public bool HasAction { get; set; } = false;
    }
}
