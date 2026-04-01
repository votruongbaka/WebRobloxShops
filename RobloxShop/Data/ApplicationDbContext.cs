using Microsoft.EntityFrameworkCore;
using RobloxShop.Models;

namespace RobloxShop.Data
{
    // Phải là public và kế thừa từ DbContext
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}