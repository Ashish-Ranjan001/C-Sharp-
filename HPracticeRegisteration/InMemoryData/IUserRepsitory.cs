using HPracticeRegisteration.Modals;
namespace HPracticeRegisteration.Modals;

    public interface IUserRepsitory
    {
        List<UsersModals> GetAllUsers();
        UsersModals GetUserById(int id);
        List <UsersModals> AddUser(UsersModals user);
        List <UsersModals> UpdateUser(UsersModals user);
        List<UsersModals> DeleteUser(int id);
     }


