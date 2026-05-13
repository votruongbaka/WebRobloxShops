using Microsoft.EntityFrameworkCore;
using RobloxShop.Controllers;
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
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<CartItem> Cart { get; set; }
    }
}