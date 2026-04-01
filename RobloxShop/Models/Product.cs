namespace RobloxShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } // Tên dịch vụ/Acc
        public string ImageUrl { get; set; } // Link ảnh
        public decimal Price { get; set; } // Giá tiền
        public int SalesCount { get; set; } // Số giao dịch (vd: 13.529)
        public string Category { get; set; } // Loại: Robux, Acc Free Fire...
    }
}
