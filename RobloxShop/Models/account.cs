namespace RobloxShop.Models
{
    public class account 
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsSold { get; set; }
        public int CategoryId { get; set; }
    }
}