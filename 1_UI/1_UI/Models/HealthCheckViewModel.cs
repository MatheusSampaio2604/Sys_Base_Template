namespace _1_UI.Models
{
    public class HealthCheckViewModel
    {
        public IEnumerable<ServerStatusItemViewModel> Servers { get; set; } = [];
    }

    public class ServerStatusItemViewModel
    {
        public string Name { get; set; } = "";
        public string Status { get; set; } = "UNKNOWN"; // UP / DOWN
    }
}
