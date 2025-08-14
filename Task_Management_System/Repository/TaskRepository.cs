using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Task_Management_System.DataBaseContext;
using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public class TaskRepository : ITaskRepository
    {
        public readonly DatabaseContextFile databaseContextFile;
        public readonly IMapper mapper;

        public TaskRepository(DatabaseContextFile databaseContextFile, IMapper mapper)
        {
            this.databaseContextFile = databaseContextFile;
            this.mapper = mapper;
        }

        public async Task AddTaskAsync(TaskUIModel task)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            var taskEntity = mapper.Map<TaskDBModel>(task); // Assuming TaskEntity is the database model
            await databaseContextFile.Tasks.AddAsync(taskEntity);
            await databaseContextFile.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            // Retrieve the task entity from the database
            var taskEntity = await databaseContextFile.Tasks.FindAsync(id);

            // Check if the task exists
            if (taskEntity == null)
            {
                throw new KeyNotFoundException($"Task with ID {id} not found.");
            }

            // Remove the task from the database
            databaseContextFile.Tasks.Remove(taskEntity);

            // Save changes to the database
            await databaseContextFile.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskUIModel>> GetAllTasksAsync()
        {
            // Retrieve all tasks from the database
            var taskEntities = await databaseContextFile.Tasks.ToListAsync();

            // Map the database models to UI models
            var taskUIModels = mapper.Map<IEnumerable<TaskUIModel>>(taskEntities);

            // Return the mapped UI models
            return taskUIModels;
        }

        public async Task<TaskUIModel> GetTaskByIdAsync(int id)
        {
            // Retrieve the task entity from the database
            var taskEntity = await databaseContextFile.Tasks.FindAsync(id);

            // Check if the task exists
            if (taskEntity == null)
            {
                throw new KeyNotFoundException($"Task with ID {id} not found.");
            }

            // Map the database model to the UI model
            var taskUIModel = mapper.Map<TaskUIModel>(taskEntity);

            // Return the mapped UI model
            return taskUIModel;
        }

        public async Task UpdateTaskAsync(TaskUIModel task)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            // Retrieve the task entity from the database
            var taskEntity = await databaseContextFile.Tasks.FindAsync(task.Id);

            // Check if the task exists
            if (taskEntity == null)
            {
                throw new KeyNotFoundException($"Task with ID {task.Id} not found.");
            }

            // Update the task entity with new values
            taskEntity.Title = task.Title;
            taskEntity.Description = task.Description;
            taskEntity.DueDate = task.DueDate;
            taskEntity.ProjectId = task.ProjectId;

            // Save changes to the database
            await databaseContextFile.SaveChangesAsync();
        }
    }
}
