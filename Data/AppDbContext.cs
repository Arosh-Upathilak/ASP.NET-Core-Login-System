using Microsoft.EntityFrameworkCore;

namespace CookieAuthApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CookieAuthApp.Models.User> Users { get; set; }
    }
}