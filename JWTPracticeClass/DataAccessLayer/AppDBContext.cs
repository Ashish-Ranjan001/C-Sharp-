using Microsoft.EntityFrameworkCore;    
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;    
using Microsoft.AspNetCore.Identity;
namespace JWTPracticeClass.DataAccessLayer
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
    {
    }
}