using AssignmentFinal.Models;
using AssignmentFinal.Repsitory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentFinal.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        [HttpGet]
        [Route("api/displayalldepartment")]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await departmentRepository.GetAllDepartments();
            return Ok(departments);
        }

        [HttpGet]
        [Route("api/displayalldepartmentbyid/{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await departmentRepository.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }

        [HttpPost]
        [Route("api/adddepartment")]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentModel department)
        {
            if (department == null)
            {
                return BadRequest();
            }
            var createdDepartment = await departmentRepository.AddDepartment(department);
            return CreatedAtAction(nameof(GetDepartmentById), new { id = createdDepartment.DepartmentId }, createdDepartment);
        }

        [HttpDelete]
        [Route("api/deletedepartment")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var result = await departmentRepository.DeleteDepartment(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Employee deleted SuccessFully");
        }

        [HttpPut]
        [Route("api/updatedepartment/{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentModel department)
        {
            if (department == null || department.DepartmentId != id)
            {
                return BadRequest();
            }
            var result = await departmentRepository.UpdateDepartment(id, department);
            if (!result)
            {
                return NotFound();
            }
            return Ok("Updated Successfully");
        }
    }
}
