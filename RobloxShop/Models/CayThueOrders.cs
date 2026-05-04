using System;

namespace RobloxShop.Models
{
    public class CayThueOrders
    {
        public int Id { get; set; }
        public string CustomerUser { get; set; }
        public string RobloxAccount { get; set; }
        public string RobloxPassword { get; set; }
        public string BackupCode { get; set; }
        public string GameType { get; set; }
        public string SelectedTask { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}