using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Upload_Feature.Models;

namespace Upload_Feature.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost] // Changed to HttpPost as it seems more appropriate for user registration
        public IActionResult RegisterUser([FromForm] UserModel user) // Added [FromForm] to bind form data
        {
            if (user.ProfilePictuer != null)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, user.ProfilePictuer.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    user.ProfilePictuer.CopyTo(stream);
                }
            }

            return Ok(user); // Changed to return Ok() with the user object
        }
    }
}