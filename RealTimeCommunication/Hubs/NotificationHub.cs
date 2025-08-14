using Microsoft.AspNetCore.SignalR;
using RealTimeCommunication.Models;

namespace RealTimeCommunication.Hubs
{
    public class NotificationHub:Hub
    {
        public override Task OnConnectedAsync()
        {
            ConnectedUsers.UserId.Add(Context.ConnectionId);
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            ConnectedUsers.UserId.Remove(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}
