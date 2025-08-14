using System.Reflection.Metadata.Ecma335;
using EntityFrameworrk.DataAccessLayer;
using EntityFrameworrk.Modals;

namespace EntityFrameworrk.Repository
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly RegisterDBContext registerDBContext;

        public RegisterRepository(RegisterDBContext registerDBContext)
        {
            this.registerDBContext = registerDBContext;
        }

        int IRegisterRepository.DeleteUser(string email)
        {
            RegisterModel? register = registerDBContext.Register.Where(x => x.Emailid == email).FirstOrDefault();
            if (register != null)
            {
                registerDBContext.Register.Remove(register);
                return registerDBContext.SaveChanges();
            }
            return 0;
        }

        RegisterModel IRegisterRepository.GetUser(string email)
        {
            return registerDBContext.Register.Where(x => x.Emailid == email).FirstOrDefault();
        }

        int IRegisterRepository.RegisterUser(RegisterModel register)
        {
            registerDBContext.Register.Add(register);
            return registerDBContext.SaveChanges();
        }

        int IRegisterRepository.update(string email, RegisterModel register)
        {
            RegisterModel? existingRegister = registerDBContext.Register.Where(x => x.Emailid == email).FirstOrDefault();
            if (existingRegister != null)
            {
                existingRegister.UserName = register.UserName;
                existingRegister.PhoneNumber = register.PhoneNumber;
                existingRegister.Password = register.Password;
                existingRegister.SecurityQuestion = register.SecurityQuestion;
                existingRegister.SecurityAnswer = register.SecurityAnswer;
                return registerDBContext.SaveChanges();
            }
            return 0;
        }

        List<RegisterModel> IRegisterRepository.GetAllUsers()
        {
            var x = registerDBContext.Register.ToList();
            return x;
        }

        int IRegisterRepository.UpdatePassword(string email, RegisterModel register)
        {
            RegisterModel? existingRegister = registerDBContext.Register.Where(x => x.Emailid == email).FirstOrDefault();
            if (existingRegister != null)
            {
                existingRegister.Password = register.Password;
                return registerDBContext.SaveChanges();
            }
            return 0;
        }
    }
}
