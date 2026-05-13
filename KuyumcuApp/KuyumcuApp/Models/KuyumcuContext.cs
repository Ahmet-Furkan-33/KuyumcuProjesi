using KuyumcuApp.Models;
using Microsoft.EntityFrameworkCore; 
using Microsoft.Net.Http.Headers;

namespace KuyumcuAppApp.Data 
{
    public class KuyumcuContext : DbContext
    {
        public KuyumcuContext(DbContextOptions<KuyumcuContext> options): base(options) 
        { 
            
        }
        public DbSet<Gold> golds => Set<Gold>();  
       
    }
    
}