using MaisonetteAPI.Entities;
using Microsoft.AspNetCore.SignalR;


namespace MaisonetteAPI.Hubs
{
    public class HouseHub : Hub
    {
        public void NewState(HouseState state)
        {
            Clients.All.SendAsync("newState", state);
        }
    }
}
