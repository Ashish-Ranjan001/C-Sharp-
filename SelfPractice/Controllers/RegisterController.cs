using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SelfPractice.DataAccessLayer;
using SelfPractice.Modals;
using SelfPractice.Repsitory;

namespace SelfPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterRepository registerRepository;

        public RegisterController(IRegisterRepository registerRepository)
        {
            this.registerRepository = registerRepository;
        }

        //[HttpGet]
        ////[Authorize (Roles ="Admin")]

        ////https://localhost:7198/api/Register
        //public async Task<IActionResult> GetAllUsers()
        //{
        //    var result = await registerRepository.GetAllUsers();
        //    if (result == null)
        //    {
        //        return NotFound("No users found");
        //    }
        //    return Ok(result);
        //}

        //[HttpDelete("{Email}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> DeleteUserById(string Email)
        //{
        //    var result = await registerRepository.DeleteUser(Email);
        //    if (result == true)
        //    {
        //        return Ok("User Deleted Successfully");
        //    }
        //    return BadRequest();
        //}

        //[HttpGet("{Email}")]
        //public async Task<IActionResult> GetUserById(string Email)
        //{
        //    var result = await registerRepository.GetUserById(Email);
        //    if (result != null)
        //    {
        //        return Ok(result);
        //    }
        //    return BadRequest();
        //}

        [HttpPost]
       // [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> AddNewUser(RegisterUIModal registerUIModal)
        {
            var result = await registerRepository.RegisterUser(registerUIModal);
            if (result == true)
            {
                return Ok(registerUIModal);
            }
            return BadRequest();
        }

       // [HttpPut]

        //public async Task<IActionResult> UpdateUser(string Email,RegisterDBModal registerDBModal)
        //{
            
        //}

    }
}


