using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_FirstProject.Controllers
{

    [Route("Ashish/[controller]/[Action]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello World");
        }

        [HttpDelete]
        public IActionResult Delete(
            int id)
        {
            return Ok("Deleted");
        }
    }
}
