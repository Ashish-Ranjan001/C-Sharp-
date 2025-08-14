using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SelfPractice.DataAccessLayer;
using SelfPractice.Modals;

namespace SelfPractice.Repsitory
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly SelfDbContext selfDbContext;
        private readonly IMapper mapper;
        public RegisterRepository(SelfDbContext selfDbContext, IMapper mapper)
        {
            this.selfDbContext = selfDbContext;
            this.mapper = mapper;
        }

        //public async Task<bool> DeleteUser(String Email)
        //{
        //    var result = await selfDbContext.RegisterDB.FindAsync(Email);
        //    if (result != null)
        //    {
        //        selfDbContext.RegisterDB.Remove(result);
        //        selfDbContext.SaveChanges();
        //        return true;
        //    }
        //    return false;
        //}

        //public async Task<List<RegisterUIModal>> GetAllUsers()
        //{
        //   var result = await selfDbContext.RegisterDB.ToListAsync();
        //    List<RegisterUIModal> user = mapper.Map<List<RegisterUIModal>>(result);
        //    return user;
        //}

        //public async Task<RegisterUIModal> GetUserById(String Email)
        //{
        //    var result = await selfDbContext.RegisterDB.FindAsync(Email);
        //    if (result != null)
        //    {
        //        RegisterUIModal registerUIModal = mapper.Map<RegisterUIModal>(result);
        //        return registerUIModal;
        //    }
        //    return new RegisterUIModal();
        //}

        public async Task<bool> RegisterUser(RegisterUIModal registerUIModal)
        {
            var result = mapper.Map<RegisterDBModal>(registerUIModal);
            await selfDbContext.RegisterDB.AddAsync(result);
            await selfDbContext.SaveChangesAsync();
            return true;
        }

        //public Task<bool> UpdateUser(RegisterUIModal registerUIModal)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
