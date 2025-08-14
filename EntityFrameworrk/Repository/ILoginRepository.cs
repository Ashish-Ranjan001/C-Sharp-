using EntityFramework.Modals;

namespace EntityFramework.Services
{
    public interface IloginRepository
    {
        bool ValidateUser(LoginModel loginModel);
    }
}