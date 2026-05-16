namespace RobloxShop.Models
{
    public class BankTransaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string OrderCode { get; set; }
        public decimal Amount { get; set; }
        public int Status { get; set; } // 0: Chờ, 1: Thành công
        public DateTime CreatedAt { get; set; }
    }
}