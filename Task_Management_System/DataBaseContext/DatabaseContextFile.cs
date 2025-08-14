using Microsoft.EntityFrameworkCore;
using Task_Management_System.Models;

namespace Task_Management_System.DataBaseContext
{
    public class DatabaseContextFile : DbContext
    {
        public DatabaseContextFile(DbContextOptions<DatabaseContextFile> options) : base(options)
        {
        }
       public DbSet<ProjectDBModel> Projects { get; set; }
        public DbSet<TaskDBModel> Tasks { get; set; }
        public DbSet<UserDBModel> Users { get; set; }
    
    }
}
