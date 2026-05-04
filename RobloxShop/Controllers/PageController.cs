using Microsoft.AspNetCore.Mvc;

namespace RobloxShop.Controllers
{
    public class PageController : Controller
    {
        public IActionResult About() => View(); // Về chúng tôi
        public IActionResult Privacy() => View(); // Chính sách bảo mật
        public IActionResult Terms() => View(); // Điều khoản
        public IActionResult SalesPolicy() => View(); // Chính sách bán hàng
        public IActionResult RefundPolicy() => View(); // Chính sách đổi trả
        public IActionResult NapTien() => View(); // Hướng dẫn nạp tiền
        public IActionResult LuckyWheel() => View();
    }
}