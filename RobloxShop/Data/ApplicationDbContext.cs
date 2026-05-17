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
        public DbSet<account> Accounts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CartItem> Cart { get; set; }
        public DbSet<BankTransaction> BankTransactions { get; set; }
        public DbSet<BankTransaction> RechargeHistory { get; set; }
        // Dán 2 dòng mới vào đây nè Trường
        public DbSet<CayThueServices> CayThueServices { get; set; }
        public DbSet<CayThueOrders> CayThueOrders { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}