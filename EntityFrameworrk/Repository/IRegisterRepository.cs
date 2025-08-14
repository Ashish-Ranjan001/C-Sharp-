using System;
using EntityFrameworrk.Modals;

namespace EntityFrameworrk.Repository
{
    public interface IRegisterRepository
    {
        int RegisterUser(RegisterModel register);
        int update(String email,RegisterModel register);
        RegisterModel GetUser(String email);
        int DeleteUser(String email);
        List<RegisterModel> GetAllUsers();
        int UpdatePassword(string email, RegisterModel register);
    }
}

