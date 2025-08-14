using SelfPractice.Modals;
namespace SelfPractice.Repsitory
{
    public interface ILoginInterface
    {
        Task<bool> LoginUser(LoginModel loginModel);
    }
}
