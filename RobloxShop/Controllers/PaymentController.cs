using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace RobloxShop.Controllers
{
    public class PaymentController : Controller
    {
        
        [HttpPost]
[HttpPost]
public IActionResult CreatePayment(decimal amount)
{
    var vnpay = new VnPayLibrary();
    var payDate = DateTime.Now;

    // Các tham số Bắt buộc theo tài liệu 2.1.0 bạn gửi
    vnpay.AddRequestData("vnp_Version", "2.1.0");
    vnpay.AddRequestData("vnp_Command", "pay");
    vnpay.AddRequestData("vnp_TmnCode", "2QXUI4J4"); // Dùng TmnCode của bạn nếu có
    vnpay.AddRequestData("vnp_Amount", (amount * 100).ToString("0")); // Nhân 100 và xóa dấu thập phân
    vnpay.AddRequestData("vnp_CreateDate", payDate.ToString("yyyyMMddHHmmss"));
    vnpay.AddRequestData("vnp_CurrCode", "VND");
    vnpay.AddRequestData("vnp_IpAddr", "127.0.0.1");
    vnpay.AddRequestData("vnp_Locale", "vn");
    vnpay.AddRequestData("vnp_OrderInfo", "Nap tien vao tai khoan " + User.Identity.Name); // Không dấu
    vnpay.AddRequestData("vnp_OrderType", "other");
    vnpay.AddRequestData("vnp_ReturnUrl", "https://localhost:5268/Payment/VnpayReturn");
    vnpay.AddRequestData("vnp_TxnRef", payDate.Ticks.ToString()); 

    // THAM SỐ QUAN TRỌNG: Thời gian hết hạn (Ví dụ: 15 phút sau khi tạo)
    vnpay.AddRequestData("vnp_ExpireDate", payDate.AddMinutes(15).ToString("yyyyMMddHHmmss"));

    string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html?vnp_Amount=1806000&vnp_Command=pay&vnp_CreateDate=20210801153333&vnp_CurrCode=VND&vnp_IpAddr=127.0.0.1&vnp_Locale=vn&vnp_OrderInfo=Thanh+toan+don+hang+%3A5&vnp_OrderType=other&vnp_ReturnUrl=https%3A%2F%2Fdomainmerchant.vn%2FReturnUrl&vnp_TmnCode=DEMOV210&vnp_TxnRef=5&vnp_Version=2.1.0&vnp_SecureHash=3e0d61a0c0534b2e36680b3f7277743e8784cc4e1d68fa7d276e79c23be7d6318d338b477910a27992f5057bb1582bd44bd82ae8009ffaf6d141219218625c42";
    string vnp_HashSecret = "HMACSHA512"; // Dùng HashSecret của bạn nếu có
    
    string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
    
    return Redirect(paymentUrl);
}
public async Task<IActionResult> VnpayReturn()
{
    var vnpay = new VnPayLibrary();
    foreach (var (key, value) in Request.Query)
    {
        vnpay.AddResponseData(key, value);
    }

    string hashSecret = "889OQZ5J3PUP0ID6I9X1Y3U9W1S9Y5X8";
    bool checkSignature = vnpay.ValidateSignature(Request.Query["vnp_SecureHash"], hashSecret);

    if (checkSignature && Request.Query["vnp_ResponseCode"] == "00")
    {
        
        return View("Success"); 
    }
    
    return View("Error"); 
}
    }
    
    }