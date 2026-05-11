namespace RobloxShop.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        // Thuộc tính này sẽ trả về true nếu RequestId không null hoặc rỗng, giúp hiển thị thông tin lỗi chi tiết hơn khi cần thiết.

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
