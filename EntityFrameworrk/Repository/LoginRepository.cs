using EntityFramework.Modals;
using EntityFrameworrk.DataAccessLayer;
using EntityFrameworrk.Modals;

namespace EntityFramework.Services
{
    public class LoginRepositry : IloginRepository
    {
        private readonly RegisterDBContext registerDBContext;

        public LoginRepositry(RegisterDBContext registerDBContext)
        {
            this.registerDBContext = registerDBContext;
        }

        public bool ValidateUser(LoginModel loginModel)
        {
            //var user = registerDBContext.Register.FirstOrDefault(u => u.Emailid == loginModel.Emailid && u.Password == loginModel.Password);
            var user = registerDBContext.Register.Where(u => u.Emailid == loginModel.Emailid && u.Password == loginModel.Password).FirstOrDefault();


            if (user != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}