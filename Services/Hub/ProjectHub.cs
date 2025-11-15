using Microsoft.AspNetCore.SignalR;

namespace Nash_Manassas.Hub;

public class ProjectHub: Microsoft.AspNetCore.SignalR.Hub
{
    public async Task BroadcastLog(string message)
    {
        await Clients.All.SendAsync("logEvent", message);
    }
}