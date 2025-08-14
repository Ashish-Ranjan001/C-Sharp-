using AssignmentFinal.DataAccessLayer;
using AssignmentFinal.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace AssignmentFinal.Repsitory
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly ProjectDBContext projectDBContext;
        public EmployeeRepository(ProjectDBContext projectDBContext)
        {
            this.projectDBContext = projectDBContext;
        }
      
        public async Task<bool> AddEmployee(EmployeesModel employee)
        {
           
            employee.Password = BCrypt.Net.BCrypt.HashPassword(employee.Password);

            projectDBContext.Employees.Add(employee);
            await projectDBContext.SaveChangesAsync();
            return true;
        }


      
        public async Task<EmployeesModel?> Login(string email, string password)
        {
            var employee = await projectDBContext.Employees.FirstOrDefaultAsync(e => e.Email == email);

          
            if (employee == null || !BCrypt.Net.BCrypt.Verify(password, employee.Password))
            {
                return null;
            }

            return employee;
        }
    }
}
