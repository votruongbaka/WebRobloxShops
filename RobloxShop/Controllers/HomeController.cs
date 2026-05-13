using Dapper;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient; // Thêm dòng này
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using RobloxShop.Data;
using RobloxShop.Models;
using System.Diagnostics;

namespace RobloxShop.Controllers
{
    public class HomeController : Controller
    {
        
// Trang Dịch vụ Robux
public IActionResult RobuxService()
{
    return View();
}
public IActionResult Category()
{
    return View();
}
public IActionResult Details()
{
    return View();
}

// Trang Cày thuê / Nhiệm vụ
public IActionResult CayThueService()
{
    return View();
}


// Trang Bán Acc
public IActionResult BanAccService()
{
    return View();
}
[HttpPost]
public IActionResult SendContact(string name, string phone, string message)
{
    var email = new MimeKit.MimeMessage();
    email.From.Add(MailboxAddress.Parse("votruong12114@gmail.com"));
    email.To.Add(MailboxAddress.Parse("2424802010467@student.tdmu.edu.vn")); // Mail nhận
    email.Subject = "Khách hàng liên hệ từ Shop Roblox";
    
    email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { 
        Text = $"<b>Họ tên:</b> {name}<br><b>SĐT:</b> {phone}<br><b>Nội dung:</b> {message}" 
    };

    using var smtp = new SmtpClient();
    // Kết nối tới server Gmail
    smtp.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
    
    // QUAN TRỌNG: Dùng "Mật khẩu ứng dụng", không phải mật khẩu thường
    smtp.Authenticate("votruong12114@gmail.com", "cjuk reiq fnbw lvjj");
    
    smtp.Send(email);
    smtp.Disconnect(true);

    return Json(new { success = true, message = "Gửi thành công!" });
}
        



    
        // ... Các hàm cũ  ...
        [HttpGet]
        public IActionResult service()
        {
            return View();
        }
    

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        private readonly AppDbContext _context;
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }
        public IActionResult ChangePassword()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult listaccR()
        {
            return View();
        }
        
        public IActionResult Account()
        {
            return View();
        }
        public IActionResult contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Robux()
        {
            return View();
        }

    }

}

