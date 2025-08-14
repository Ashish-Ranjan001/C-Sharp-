using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public interface IUserRepository
    {

        Task<IEnumerable<UserUIModel>> GetAllUsersAsync();
        Task<UserUIModel> GetUserByIdAsync(int id);
        Task AddUserAsync(UserUIModel user);
        Task UpdateUserAsync(UserUIModel user);
        Task DeleteUserAsync(int id);

        Task <bool> LoginUser(UserUIModel user)

    }
}
