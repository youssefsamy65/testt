using Microsoft.EntityFrameworkCore;
using UserApp.Models;   // match namespace exactly

namespace UserApp.Data   // root namespace = UserApp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
