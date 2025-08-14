using SelfPractice.Modals;
namespace SelfPractice.Repsitory

{
    public interface IRegisterRepository
    {
        Task<bool> RegisterUser(RegisterUIModal registerUIModal);
        //Task<bool> UpdateUser(RegisterUIModal registerUIModal);
        //Task<bool> DeleteUser(String Email);
        //Task<List<RegisterUIModal>> GetAllUsers();
        //Task<RegisterUIModal> GetUserById(String Email);
    }
}
