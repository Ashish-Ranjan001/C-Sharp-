using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public interface IProjectRepository
    {

        Task<IEnumerable<ProjectUIModel>> GetAllProjectsAsync();
        Task<ProjectUIModel> GetProjectByIdAsync(int id);
        Task AddProjectAsync(ProjectUIModel project);
        Task UpdateProjectAsync(ProjectUIModel project);
        Task DeleteProjectAsync(int id);

    }
}
