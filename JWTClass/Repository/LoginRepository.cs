using JWTClass.DataAccessLyaer;
using JWTClass.Models;
using Microsoft.EntityFrameworkCore;

namespace JWTClass.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly DataDbContext dataDbContext;
        public LoginRepository(DataDbContext dataDbContext)
        {
            this.dataDbContext = dataDbContext;
        }
        public string Login(string username, string password)
        { 
            var user = dataDbContext.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                return "Login successful";
            }
            else
            {
                return "Login failed";
            }
        }
        public async Task<UserModels> GetUserByUsername(string username)
        {
            return await dataDbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}
