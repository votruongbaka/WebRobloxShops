using Microsoft.AspNetCore.Mvc;
using RobloxShop.Models;
using RobloxShop.Data;
namespace RobloxShop.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public PaymentController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult CreatePayment(decimal amount)
        {
            // kiểm tra đăng nhập
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập";
                return RedirectToAction("Login", "Account");
            }

            // tạo mã giao dịch
            string orderId = DateTime.Now.Ticks.ToString();

            string tmnCode = _configuration["Vnpay:TmnCode"];
            string hashSecret = _configuration["Vnpay:HashSecret"];

            string returnUrl =
                "https://localhost:5268/Payment/PaymentCallback";

            string paymentUrl =
                "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";

            var vnpay = new SortedList<string, string>();

            vnpay.Add("vnp_Version", "2.1.0");
            vnpay.Add("vnp_Command", "pay");
            vnpay.Add("vnp_TmnCode", tmnCode);
            vnpay.Add("vnp_Amount", ((int)amount * 100).ToString());
            vnpay.Add("vnp_CreateDate",
                DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.Add("vnp_CurrCode", "VND");
            vnpay.Add("vnp_IpAddr",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            vnpay.Add("vnp_Locale", "vn");
            vnpay.Add("vnp_OrderInfo", "Nap tien");
            vnpay.Add("vnp_OrderType", "other");
            vnpay.Add("vnp_ReturnUrl", returnUrl);
            vnpay.Add("vnp_TxnRef", orderId);

            string query = string.Join("&",
                vnpay.Select(x =>
                    $"{x.Key}={Uri.EscapeDataString(x.Value)}"));

            string secureHash =
                CreateHmacSHA512(hashSecret, query);

            paymentUrl +=
                "?" + query +
                "&vnp_SecureHash=" + secureHash;

            return Redirect(paymentUrl);
        }

        public IActionResult PaymentCallback()
        {
            string responseCode =
                Request.Query["vnp_ResponseCode"];

            string amountString =
                Request.Query["vnp_Amount"];

            if (responseCode == "00")
            {
                var userId =
                    HttpContext.Session.GetInt32("UserId");

                if (userId != null)
                {
                    var user =
                        _context.Users
                        .FirstOrDefault(x => x.Id == userId);

                    if (user != null)
                    {
                        decimal amount =
                            decimal.Parse(amountString) / 100;

                        user.Balance += amount;

                        _context.SaveChanges();
                    }
                }

                TempData["Success"] =
                    "Nạp tiền thành công";

                return RedirectToAction(
                    "Index",
                    "Home");
            }

            TempData["Error"] =
                "Thanh toán thất bại";

            return RedirectToAction(
                "Index",
                "Home");
        }

        private string CreateHmacSHA512(
            string key,
            string inputData)
        {
            using (var hmac =
                new System.Security.Cryptography
                .HMACSHA512(
                    System.Text.Encoding.UTF8.GetBytes(key)))
            {
                byte[] hashValue =
                    hmac.ComputeHash(
                        System.Text.Encoding.UTF8
                        .GetBytes(inputData));

                return BitConverter
                    .ToString(hashValue)
                    .Replace("-", "")
                    .ToLower();
            }
        }
    }
}