using Microsoft.EntityFrameworkCore;

namespace SelfPractice.DataAccessLayer
{
    public class SelfDbContext:DbContext
    {
        public SelfDbContext(DbContextOptions<SelfDbContext> options) : base(options)
        {
        }
        public DbSet<Modals.ProductDBModals> ProductDB { get; set; } 
        public DbSet<Modals.RegisterDBModal> RegisterDB { get; set; } 
     
        
    }
}
