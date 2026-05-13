using Microsoft.EntityFrameworkCore;
using RobloxShop.Controllers;
using RobloxShop.Models;

namespace RobloxShop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Toàn bộ các bảng phải nằm trong này
        public DbSet<User> Users { get; set; }
<<<<<<< HEAD
        public DbSet<account> Accounts { get; set; }
        public DbSet<Category> Categories { get; set; }

        // Dán 2 dòng mới vào đây nè Trường
        public DbSet<CayThueServices> CayThueServices { get; set; }
        public DbSet<CayThueOrders> CayThueOrders { get; set; }
=======
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<CartItem> Cart { get; set; }
>>>>>>> origin/nguyen
    }
}