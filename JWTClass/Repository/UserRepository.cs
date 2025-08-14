using JWTClass.DataAccessLyaer;
using JWTClass.Models;
using Microsoft.EntityFrameworkCore;
using JWTClass.Controllers;
namespace JWTClass.Repository
{
    public class UserRepository : IUserRepository
    {
         private readonly DataDbContext dataDbContext;
            public UserRepository(DataDbContext dataDbContext)
        {
            this.dataDbContext = dataDbContext;
        }

        public async Task AddUser(UserModels user)
        {
            await dataDbContext.Users.AddAsync(user);
            await dataDbContext.SaveChangesAsync();
        }

        public async Task DeleteUser(int id)
        {
            var user = await dataDbContext.Users.FindAsync(id);
            if (user != null)
            {
                dataDbContext.Users.Remove(user);
                await dataDbContext.SaveChangesAsync();
            }
        }

        public async Task<List<UserModels>> GetAllUsers()
        {
            return await dataDbContext.Users.ToListAsync();
        }

        public async Task<UserModels?> GetUserById(int id)
        {
            return await dataDbContext.Users.FindAsync(id);
        }

        public async Task<UserModels?> GetUserByUsername(string username)
        {
            return await dataDbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task UpdateUser(UserModels user)
        {
            var existingUser = await dataDbContext.Users.FindAsync(user.Id);
            if (existingUser != null)
            {
                existingUser.Username = user.Username;
                existingUser.Password = user.Password;
                existingUser.Email = user.Email;
                existingUser.Roles = user.Roles;
                await dataDbContext.SaveChangesAsync();
            }
        }

        public async Task<bool> UserExists(string username)
        {
            return await dataDbContext.Users.AnyAsync(u => u.Username == username);
        }
    }
}
