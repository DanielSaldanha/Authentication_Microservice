using Authentication_Microservice.Model;
using Microsoft.EntityFrameworkCore;
namespace Authentication_Microservice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Cadastro { get; set; }
    }
}
