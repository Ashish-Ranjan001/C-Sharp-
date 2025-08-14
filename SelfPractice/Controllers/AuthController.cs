using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SelfPractice.Modals;
using SelfPractice.Repsitory;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SelfPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILoginInterface loginRepository;

        public AuthController(IConfiguration configuration, ILoginInterface loginRepository)
        {
            _configuration = configuration;
            this.loginRepository = loginRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel request)
        {
            if (ModelState.IsValid)
            {
                var isAuthenticated = await loginRepository.LoginUser(request);
                if (isAuthenticated)
                {
                    // Create a RegisterDBModal object to pass to GenerateJwtToken
                    var user = new RegisterDBModal
                    {
                        Email = request.EmailId,
                        Role = "User" // Assign a default or appropriate role
                    };

                    var token = GenerateJwtToken(user);
                    return Ok(new { Token = token });
                }
                return Unauthorized("Invalid user credentials.");
            }
            return BadRequest("Invalid Request Body");
        }

        private string GenerateJwtToken(RegisterDBModal user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
{
    new(ClaimTypes.NameIdentifier, user.Email ?? ""),
    new(ClaimTypes.Email, user.Email ?? ""),
    new(ClaimTypes.Role, user.Role ?? "")

};

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
