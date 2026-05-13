using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using RobloxShop.Data;
using RobloxShop.Models;

namespace RobloxShop.Controllers
{
    public class MkController : Controller
    {
        private readonly AppDbContext _context;

        public MkController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Giao diện trang Quên mật khẩu
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View("~/Views/Account/ForgotPassword.cshtml");
        }

        // 2. Action xử lý gửi OTP (Khớp với AJAX: /MK/SendOTP)
        [HttpPost]
       [HttpPost]
public async Task<IActionResult> SendOTP(string email)
{
    // 1. Kiểm tra tài khoản có tồn tại không (Dùng bảng Users giống AccountController)
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email || u.Username == email);
    
    if (user == null) 
    {
        // Trả về lỗi 404 để Ajax hiện thông báo "Tài khoản không tồn tại"
        return NotFound("Tài khoản không tồn tại trên hệ thống!"); 
    }

    // 2. Nếu có mới tạo OTP
    string otp = new Random().Next(100000, 999999).ToString();
    HttpContext.Session.SetString("ResetOTP", otp);
    HttpContext.Session.SetString("ResetEmail", user.Username); // Lưu Username để Reset

    try {
        await SendEmailAsync(email, "Mã xác nhận", $"Mã của bạn là: <b>{otp}</b>");
        return Ok("Thành công");
    } catch (Exception ex) {
        return StatusCode(500, "Lỗi gửi mail: " + ex.Message);
    }
}
        // 3. Xác nhận OTP người dùng nhập vào
        [HttpPost]
        public IActionResult VerifyOTP(string otpInput)
        {
            var sessionOtp = HttpContext.Session.GetString("ResetOTP");
            if (!string.IsNullOrEmpty(otpInput) && otpInput == sessionOtp)
            {
                return Ok(new { success = true });
            }
            return BadRequest("OTP sai!");
        }
        // 4. Hàm bổ trợ gửi Email (Private)
        private async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("RobloxShop", "luonthanhleo@gmail.com")); // Thay bằng email thật
            message.To.Add(new MailboxAddress("", email));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlMessage };

            using (var client = new SmtpClient())
            {
                // ⚠️ BỎ check SSL (chỉ dùng khi dev)
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                // Dùng App Password 16 ký tự của Google
                await client.AuthenticateAsync("luonthanhleo@gmail.com", "jijl mcbt ywrb vcpv");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string password)
        {
            // 1. Lấy Username từ Session
            var username = HttpContext.Session.GetString("ResetEmail");
            if (string.IsNullOrEmpty(username)) return BadRequest("Phiên làm việc hết hạn!");

            // 2. Tìm tài khoản (Dùng đúng bảng Users và đúng cột Username)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return NotFound("Tài khoản không tồn tại!");

            // 3. MÃ HÓA MẬT KHẨU (Để hết lỗi FormatException Base-64)
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, password);

            // 4. Lưu
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // 5. Dọn dẹp
            HttpContext.Session.Remove("ResetEmail");
            HttpContext.Session.Remove("ResetOTP");

            return Ok("Thành công");
        }
    }
}