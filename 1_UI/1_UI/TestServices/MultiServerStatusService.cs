using _1_UI.Models;
using _1_UI.Services.Interface;

namespace _1_UI.Services
{
    public class MultiServerStatusService : IMultiServerStatusService
    {
        private readonly Random _rnd = new();

        public async Task<List<ServerStatusItemViewModel>> GetServersStatusAsync()
        {
            await Task.Delay(40);

            return new List<ServerStatusItemViewModel>
        {
            new() { Name = "API Base",  Status = _rnd.Next(0, 10) < 9 ? "UP" : "DOWN" },
            new() { Name = "API Mixing", Status = _rnd.Next(0, 10) < 7 ? "UP" : "DOWN" },
            new() { Name = "API Janus",    Status = _rnd.Next(0, 10) < 8 ? "UP" : "DOWN" },
            //new() { Name = "API ",  Status = _rnd.Next(0, 10) < 6 ? "UP" : "DOWN" },
        };
        }
    }
}
