using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RealTimeCommunication.Hubs;
using RealTimeCommunication.Models;

namespace RealTimeCommunication.Controllers
{
    public class ServerController : Controller
    {

        private readonly IHubContext<NotificationHub> hubContext;
        public ServerController(IHubContext<NotificationHub> hubContext)
        {
            this.hubContext = hubContext;
        }


        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.NoC = ConnectedUsers.UserId.Count;
            return View();
        }


        [HttpPost]
        public async Task< IActionResult> Index(Notification model)
        {
            await hubContext.Clients.All.SendAsync("ReceiveMsg", model.Message);
            return View();
        }
    }
    
}
