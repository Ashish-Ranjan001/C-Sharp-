using JWTClass.Models;

namespace JWTClass.Repository
{
    public interface ILoginRepository
    {
       Task<UserModels> GetUserByUsername(string username);
        string Login(string username, string password);
    }
}
