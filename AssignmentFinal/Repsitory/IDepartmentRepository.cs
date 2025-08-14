using AssignmentFinal.Models;

namespace AssignmentFinal.Repsitory
{
    public interface IDepartmentRepository
    {
       
        Task<List<DepartmentModel>> GetAllDepartments();

        Task<DepartmentModel> GetDepartmentById(int id);

        Task<DepartmentModel> AddDepartment(DepartmentModel department);

        Task<bool> UpdateDepartment(int id, DepartmentModel department);

        Task<bool> DeleteDepartment(int id);

    }
}
