using AssignmentFinal.DataAccessLayer;
using AssignmentFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentFinal.Repsitory
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ProjectDBContext projectDBContext;
        public DepartmentRepository(ProjectDBContext projectDBContext)
        {
            this.projectDBContext = projectDBContext;
        }
        public async Task<DepartmentModel> AddDepartment(DepartmentModel department)
        {
            projectDBContext.Departments.Add(department);
            await projectDBContext.SaveChangesAsync();
            return department;
        }
        public async Task<bool> DeleteDepartment(int id)
        {
            var department = await projectDBContext.Departments.FindAsync(id);
            if (department != null)
            {
                projectDBContext.Departments.Remove(department);
                await projectDBContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<List<DepartmentModel>> GetAllDepartments()
        {
            return await projectDBContext.Departments.ToListAsync();
        }

        public async Task<DepartmentModel> GetDepartmentById(int id)
        {
            return await projectDBContext.Departments.FindAsync(id);
        }
        public async Task<bool> UpdateDepartment(int id, DepartmentModel department)
        {
            var existingDepartment = await projectDBContext.Departments.FindAsync(id);
            if (existingDepartment != null)
            {
                existingDepartment.DepartmentName = department.DepartmentName;
                existingDepartment.Location = department.Location;
                existingDepartment.Head = department.Head;
                await projectDBContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
