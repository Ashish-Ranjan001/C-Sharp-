using Microsoft.AspNetCore.Mvc;
using EntityFramework.Modals;
using EntityFramework.Services;
using EntityFramework.Controllers;
using EntityFrameworrk.Modals;

namespace EntityFramework.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IloginRepository loginRepository;

        public AuthController(IloginRepository loginRepository)
        {
            this.loginRepository = loginRepository;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginModel loginModel)
        {
            if (loginRepository.ValidateUser(loginModel))
            {
                //return RedirectToAction("GetUser","Register",new {email=loginModel.Emailid}); 
                return RedirectToAction("GetAllUser", "Register");
            }
            return Unauthorized("Invalid credentials");
        
        }
    }
}