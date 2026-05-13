namespace RobloxShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int? SalesCount { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public int? Stock { get; set; }

        // HAI DÒNG NÀY BẮT BUỘC PHẢI CÓ DẤU ?
        public string? GameAccount { get; set; }
        public string? GamePassword { get; set; }
    }
}