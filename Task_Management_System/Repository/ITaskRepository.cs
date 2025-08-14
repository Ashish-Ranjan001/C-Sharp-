using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public interface ITaskRepository
    {

        Task<IEnumerable<TaskUIModel>> GetAllTasksAsync();
        Task<TaskUIModel> GetTaskByIdAsync(int id);
        Task AddTaskAsync(TaskUIModel task);
        Task UpdateTaskAsync(TaskUIModel task);
        Task DeleteTaskAsync(int id);

    }
}
