namespace _1_UI.Models
{
    public class AlertViewModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        public string Type { get; set; } = "success"; // success | warning | error
        public string Message { get; set; } = "";
        public bool Dismissible { get; set; } = true;
        public int? Timeout { get; set; }// ms, ex: 5000

        public string DetermineIconByType()
        {
            return (Type) switch
            {
                "success" => "✔️",
                "warning" => "⚠️",
                "error" => "❌",
                _ => "ℹ️"
            };
        }

        public string DetermineBgClassByType()
        {
            return (Type) switch
            {
                "success" => "alert-success",
                "warning" => "alert-warning",
                "error" => "alert-danger",
                _ => "alert-secondary"
            };
        }

    }
}
