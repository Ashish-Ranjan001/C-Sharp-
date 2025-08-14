
using EntityFrameworrk.Modals;
using Microsoft.EntityFrameworkCore;
namespace EntityFrameworrk.DataAccessLayer
{
    public class RegisterDBContext: DbContext
    {
        public RegisterDBContext(DbContextOptions<RegisterDBContext> options) : base(options)
        {
        }
        public DbSet<RegisterModel> Register { get; set; }

        public DbSet<ProductsModel> Products { get; set; }

      
    }

}
