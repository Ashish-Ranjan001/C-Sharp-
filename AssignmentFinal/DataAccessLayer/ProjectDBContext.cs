using Microsoft.EntityFrameworkCore;
using AssignmentFinal.Models;

namespace AssignmentFinal.DataAccessLayer
{
    public class ProjectDBContext : DbContext 
    {
        public ProjectDBContext(DbContextOptions<ProjectDBContext> options) : base(options) 
        {
        }

        public DbSet<EmployeesModel> Employees { get; set; }
        public DbSet<DepartmentModel> Departments { get; set; }
    }
}