<<<<<<< HEAD
using System.ComponentModel.DataAnnotations;

namespace RobloxShop.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal Balance { get; set; } = 0;
    }

=======
using System.ComponentModel.DataAnnotations;

namespace RobloxShop.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string? Username { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string PasswordHash { get; set; }
        public string? BVCode { get; set; } // 4 số
        public string? Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal? Balance { get; set; } = 0; // Thêm dòng này
    }

>>>>>>> origin/nguyen
}