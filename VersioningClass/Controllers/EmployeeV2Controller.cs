using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace VersioningClass.Controllers
{
    [Route("api/employee")]
    [ApiVersion("2.0")]
    [ApiController]
    public class EmployeeV2Controller : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok("Allok-------------V2");
        }
    }
}
