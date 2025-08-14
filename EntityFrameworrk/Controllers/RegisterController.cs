using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EntityFrameworrk.Controllers;
using EntityFrameworrk.DataAccessLayer;
using EntityFrameworrk.Modals;
using EntityFrameworrk.Repository;

namespace EntityFrameworrk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {

        private IRegisterRepository registerRepository;
        //Made the Constructor Here
        public RegisterController(IRegisterRepository registerRepository)
        {
            this.registerRepository = registerRepository;
        }

        // Get All users
        [HttpGet]
        public IActionResult GetAllUser()
        {
            var users = registerRepository.GetAllUsers();
            if (users != null && users.Any())
            {
                return Ok(users);
            }
            return NotFound();
        }



        //Get Method to Get User by email
        [HttpGet("{email}")]
        public IActionResult GetUser(string email)
        {
            RegisterModel register = registerRepository.GetUser(email);
            if (register != null)
            {
                return Ok(register);
            }
            return NotFound();
        }

        //Post Method to Register User
        [HttpPost]
        public IActionResult RegisterUser(RegisterModel register)
        {
            registerRepository.RegisterUser(register);
            return Ok("User Registered Successfully");
        }

        //Put Method to Update User
        [HttpPut("{email}")]
        public IActionResult UpdateUser(string email, RegisterModel register)
        {
            registerRepository.update(email, register);
            return Ok("User Updated Successfully");
        }


        //Delete Method to Remove user
        [HttpDelete("{email}")]
        public IActionResult DeleteUser(string email)
        {
            var user = registerRepository.GetUser(email);
            if (user != null)
            {
                registerRepository.DeleteUser(email);
                return Ok("User Deleted Successfully");
            }
            return NotFound();
        }

        // Put Method to Update Password
        [HttpPut("update-password/{email}")]
        public IActionResult UpdatePassword(string email, [FromBody] string newPassword)
        {
            var user = registerRepository.GetUser(email);
            if (user != null)
            {
                user.Password = newPassword;
                registerRepository.update(email, user);
                return Ok("Password Updated Successfully");
            }
            return NotFound();
        }
    }
}
