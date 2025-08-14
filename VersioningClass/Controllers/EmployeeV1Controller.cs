using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VersioningClass.Controllers
{
    [Route("api/employee")]
    [ApiVersion("1.0")]
    [ApiController]
    public class EmployeeV1Controller : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok("Allok");
        }
    }
    
    
}
