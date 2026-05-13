using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RobloxShop.Models
{
    public class account
    {
        [Key] // Xác định đây là Primary Key
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }
<<<<<<< HEAD

        [Required]
        public string Password { get; set; }

        [Column(TypeName = "decimal(18,2)")] // Khớp với kiểu dữ liệu trong SQL
=======
        public string PasswordHash { get; set; }
>>>>>>> origin/nguyen
        public decimal Price { get; set; }

        public string Description { get; set; }//abc

        public string ImageUrl { get; set; }

        public bool IsSold { get; set; } = false;

        public int CategoryId { get; set; }

        // Liên kết ngược lại bảng Categories
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } 
    }
}