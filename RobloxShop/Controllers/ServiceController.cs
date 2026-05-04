using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data; // Thay bằng namespace dự án của bạn
using RobloxShop.Models;
using System.Linq;

namespace RobloxShop.Controllers
{
    public class ServiceController : Controller
    {
        private readonly AppDbContext _context;

        public ServiceController(AppDbContext context)
        {
            _context = context;
        }

        // Trang hiển thị form cày thuê theo loại game
        [HttpGet]
        public IActionResult Index(string type)
        {
            if (string.IsNullOrEmpty(type)) return RedirectToAction("Index", "Home");

            // Lấy danh sách nhiệm vụ từ bảng CayThueServices trong SQL
            var tasks = _context.CayThueServices.Where(x => x.GameType == type).ToList();

            // Gửi dữ liệu ra giao diện
            ViewBag.GameType = type;
            ViewBag.Tasks = tasks;
            ViewBag.GameName = type switch
            {
                "BloxFruit" => "Blox Fruit",
                "LienQuan" => "Liên Quân",
                "GrowAGarden" => "Grow A Garden",
                _ => "Dịch Vụ"
            };

            return View(); // Trình duyệt sẽ tìm đến Views/Service/Index.cshtml
        }

        // Xử lý khi khách nhấn nút "Thanh Toán"
        [HttpPost]
        public IActionResult ProcessOrder(CayThueOrders order)
        {
            // Kiểm tra đăng nhập
            var username = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(username)) return BadRequest("Bạn cần đăng nhập!");

            // Lấy thông tin user để kiểm tra tiền
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null || user.Balance < order.TotalPrice) 
                return BadRequest("Số dư của bạn không đủ!");

            // Trừ tiền và lưu đơn hàng
            user.Balance -= order.TotalPrice;
            order.CustomerUser = username;
            order.Status = "Đang chờ";
            order.CreatedAt = System.DateTime.Now;

            _context.CayThueOrders.Add(order);
            _context.SaveChanges();

            return Ok("Đặt hàng thành công! Admin sẽ xử lý đơn của bạn.");
        }
    }
}