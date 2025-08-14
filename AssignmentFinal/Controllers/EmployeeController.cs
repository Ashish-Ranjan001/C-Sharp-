using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AssignmentFinal.Models;
using AssignmentFinal.Repsitory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AssignmentFinal.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IConfiguration configuration, IEmployeeRepository employeeRepository)
        {
            _configuration = configuration;
            _employeeRepository = employeeRepository;
        }
        [HttpPost]
        [Route("employee/create")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeesModel employee)
        {
            if (employee == null || string.IsNullOrEmpty(employee.Email) || string.IsNullOrEmpty(employee.Password))
                return BadRequest(new { Success = false, Message = "Invalid employee data!" });

            var isAdded = await _employeeRepository.AddEmployee(employee);

            if (!isAdded)
                return StatusCode(500, new { Success = false, Message = "Error while registering employee." });

            return Ok(new { Success = true, Message = "Employee registered successfully!" });
        }

        [HttpPost]
        [Route("employee/login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
                return BadRequest(new { Success = false, Message = "Email and Password are required!" });

            var user = await _employeeRepository.Login(loginRequest.Email, loginRequest.Password);
            if (user == null)
                return Unauthorized(new { Success = false, Message = "Invalid email or password!" });

            var token = GenerateJwtToken(user);

            return Ok(new { Success = true, Token = token, Message = "Login successful!" });
        }

        private string GenerateJwtToken(EmployeesModel users)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"] ?? throw new Exception("JWT Key missing in config")));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
           
            var userRole = string.IsNullOrEmpty(users.Role) ? "User" : users.Role;
            var claims = new[]
            {
    new Claim(ClaimTypes.Email, users.Email),
    new Claim(ClaimTypes.Role, userRole) // Use the safe fallback value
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

