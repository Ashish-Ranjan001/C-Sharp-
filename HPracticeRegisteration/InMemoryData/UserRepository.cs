using System.Security.Cryptography.X509Certificates;
using HPracticeRegisteration.Modals;
using HPracticeRegisteration.InMemoryData;

namespace HPracticeRegisteration.InMemoryData
{
    public class UserRepository : IUserRepsitory
    {
        List<UsersModals> IUserRepsitory.GetAllUsers()
        {
            throw new NotImplementedException();
        }

        UsersModals IUserRepsitory.GetUserById(int id)
        {
            throw new NotImplementedException();
        }

        List<UsersModals> IUserRepsitory.AddUser(UsersModals user)
        {
            throw new NotImplementedException();
        }

        List<UsersModals> IUserRepsitory.UpdateUser(UsersModals user)
        {
            throw new NotImplementedException();
        }

        List<UsersModals> IUserRepsitory.DeleteUser(int id)
        {
            throw new NotImplementedException();
        }

       
    }
}
