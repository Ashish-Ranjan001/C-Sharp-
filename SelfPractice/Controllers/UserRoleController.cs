
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SelfPractice.Modals;
//using SelfPractice.Repsitory;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace SelfPractice.Controllers
//{
//    [Route("api/[controller]")]/    [ApiController]
//    public class UserRoleController : ControllerBase
//    {
//        private readonly IRegisterRepository _userRepository; // Renamed to avoid ambiguity

//        public UserRoleController(IRegisterRepository userRepository)
//        {
//            _userRepository = userRepository; // Updated to match the renamed field
//        }

//        [HttpGet]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> GetAllUsers()
//        {
//            var result = await _userRepository.GetAllUsers(); // Updated to match the renamed field
//            if (result == null)
//            {
//                return NotFound("No users found");
//            }
//            return Ok(result);
//        }

//        [HttpGet("{Email")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> GetUserById(String Email)
//        {
//            var result = await _userRepository.GetUserById(Email); // Updated to match the renamed field
//            if (result != null)
//            {
//                return Ok(result);
//            }
//            return NotFound("User not found");
//        }

//        [HttpPost]
//        [Authorize(Roles = "Admin,User")]
//        public async Task<IActionResult> AddNewUser(RegisterDBModal user)
//        {
//            var result = await _userRepository.RegisterUser([FormBody] ); 
//            if (result)
//            {
//                return Ok(user);
//            }
//            return BadRequest("Failed to add user");
//        }

//        [HttpPut("{Email}")]
//        [Authorize(Roles = "Admin,User")]
//        public async Task<IActionResult> UpdateUser(String Email, IRegisterRepository user)
//        {
//            var existingUser = await _userRepository.GetUserById(Email); // Updated to match the renamed field
//            if (existingUser == null)
//            {
//                return NotFound("User not found");
//            }

//            user.Email = ;
//            var result = await _userRepository.UpdateUser(user); // Updated to match the renamed field
//            if (result)
//            {
//                return NoContent();
//            }
//            return BadRequest("Failed to update user");
//        }

//        [HttpDelete("{id}")]
//        [Authorize]
//        public async Task<IActionResult> DeleteUserById(string Email)
//        {
//            var existingUser = await _userRepository.GetUserById(Email); // Updated to match the renamed field
//            if (existingUser == null)
//            {
//                return NotFound("User not found");
//            }

//            var result = await _userRepository.DeleteUser(Email); // Updated to match the renamed field
//            if (result)
//            {
//                return Ok("User deleted successfully");
//            }
//            return BadRequest("Failed to delete user");
//        }
//    }
//}