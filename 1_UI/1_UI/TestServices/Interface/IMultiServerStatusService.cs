using _1_UI.Models;

namespace _1_UI.Services.Interface
{
    public interface IMultiServerStatusService
    {
        Task<List<ServerStatusItemViewModel>> GetServersStatusAsync();
    }
}
