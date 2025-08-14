using Microsoft.EntityFrameworkCore;
using JWTClass.Models;
namespace JWTClass.DataAccessLyaer
{
    public class DataDbContext : DbContext
    {
        // Constructor that takes DbContextOptions and passes them to the base class.
        public DataDbContext(DbContextOptions<DataDbContext> options) : base(options)
        {
        }
        // DbSet property representing the Users table in the database.
        public DbSet<UserModels> Users { get; set; } = null!;
        // This method is used to configure the model creating process.
       
       
    }
   
}
