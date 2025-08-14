using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Task_Management_System.DataBaseContext;
using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly DatabaseContextFile _dataBaseContext;
        private readonly IMapper _mapper;

        public ProjectRepository(DatabaseContextFile dataBaseContext, IMapper mapper)
        {
            _dataBaseContext = dataBaseContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProjectUIModel>> GetAllProjectsAsync()
        {
            var projectEntities = await _dataBaseContext.Projects.ToListAsync();
            return _mapper.Map<IEnumerable<ProjectUIModel>>(projectEntities);
        }

        public async Task<ProjectUIModel> GetProjectByIdAsync(int id)
        {
            var projectEntity = await _dataBaseContext.Projects.FindAsync(id);
            if (projectEntity == null)
            {
                throw new KeyNotFoundException($"Project with ID {id} not found.");
            }

            return _mapper.Map<ProjectUIModel>(projectEntity);
        }

        public async Task AddProjectAsync(ProjectUIModel project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            var projectEntity = _mapper.Map<ProjectDBModel>(project);
            await _dataBaseContext.Projects.AddAsync(projectEntity);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task UpdateProjectAsync(ProjectUIModel project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            var projectEntity = await _dataBaseContext.Projects.FindAsync(project.Id);
            if (projectEntity == null)
            {
                throw new KeyNotFoundException($"Project with ID {project.Id} not found.");
            }

            projectEntity.Name = project.Name;
            projectEntity.Description = project.Description;
          

            _dataBaseContext.Projects.Update(projectEntity);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task DeleteProjectAsync(int id)
        {
            var projectEntity = await _dataBaseContext.Projects.FindAsync(id);
            if (projectEntity == null)
            {
                throw new KeyNotFoundException($"Project with ID {id} not found.");
            }

            _dataBaseContext.Projects.Remove(projectEntity);
            await _dataBaseContext.SaveChangesAsync();
        }
    }
}