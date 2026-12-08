using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RealTimeNotificationDemo.Models;

namespace RealTimeNotificationDemo.Controllers
{
    public class NotificationController : Controller
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationController(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task<IActionResult> SendNotification()
        {
            
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "This is a real-time notification from the server!");
            return Ok(new { Message = "Notification sent successfully." });
        }
    }
}
