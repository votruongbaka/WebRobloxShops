using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RobloxShop.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Một danh mục có thể chứa nhiều tài khoản
        public virtual ICollection<account> Accounts { get; set; }
    }
}