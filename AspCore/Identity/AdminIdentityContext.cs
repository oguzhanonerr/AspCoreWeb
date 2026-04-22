using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspCore.Identity
{
    public class AdminIdentityContext : IdentityDbContext<AdminIdentityUser, AdminIdentityRole, string>
    {
        public AdminIdentityContext(DbContextOptions<AdminIdentityContext> options) : base(options)
        {
        }
    }
}
