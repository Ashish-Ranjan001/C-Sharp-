using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SelfPractice.DataAccessLayer;
using SelfPractice.Modals;
namespace SelfPractice.Repsitory
{
    public class LoginRepository : ILoginInterface 
    {
        private readonly SelfDbContext selfDbContext;

        public LoginRepository(SelfDbContext selfDbContext)
        {
            this.selfDbContext = selfDbContext;
        }
        public async Task<bool> LoginUser(LoginModel loginModal)
        {
            var result = await selfDbContext.RegisterDB.FirstOrDefaultAsync(x => x.Email == loginModal.EmailId && x.Password == loginModal.Password);
            if (result != null)
            {
                return true;
            }
            return false;
        }
    }
}