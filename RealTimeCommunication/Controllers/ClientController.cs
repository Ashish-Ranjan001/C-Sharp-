using Microsoft.AspNetCore.Mvc;

namespace RealTimeCommunication.Controllers
{
    public class ClientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
