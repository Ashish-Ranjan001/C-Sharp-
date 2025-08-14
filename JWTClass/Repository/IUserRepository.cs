using JWTClass.Models;
namespace JWTClass.Repository
{
    public interface IUserRepository
    {
        // Method to get a user by their username.
        Task<UserModels?> GetUserByUsername(string username);
        // Method to add a new user to the database.
        Task AddUser(UserModels user);
        // Method to check if a user exists in the database.
        Task<bool> UserExists(string username);
        // Method to get all users from the database.
        Task<List<UserModels>> GetAllUsers();
        // Method to get a user by their ID.
        Task<UserModels?> GetUserById(int id);
        // Method to update an existing user's information.
        Task UpdateUser(UserModels user);
        // Method to delete a user from the database.
        Task DeleteUser(int id);
    }
}
