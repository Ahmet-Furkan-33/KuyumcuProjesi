using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KuyumcuApp.Models
{
    public class IdentityContext : IdentityDbContext<IdentityUser>
    {
        
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {
            
        }

      
    }

}
