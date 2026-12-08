using Microsoft.AspNetCore.SignalR;

namespace SignalRChatApp.Hubs
{
    // Hub acts as communication center
    public class ChatHub : Hub
    {
        // Called from client
        public async Task SendMessage(string user, string message)
        {
            // Send message to all connected clients

            await Clients.All.SendAsync(
                "ReceiveMessage",
                user,
                message,
                Context.ConnectionId);
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine(
                $"Connected: {Context.ConnectionId}");

            await Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "A user joined the chat");

            await base.OnConnectedAsync();
        }
    }
}
