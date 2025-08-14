using AssignmentFinal.Models;
namespace AssignmentFinal.Repsitory
{
    public interface IEmployeeRepository
    {
        Task <bool> AddEmployee(EmployeesModel employee);
        Task<EmployeesModel> Login(string email, string password);
    }
}
