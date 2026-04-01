using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;
using RobloxShop.Models;
using System.Text.RegularExpressions;

namespace RobloxShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // 1. HIỆN GIAO DIỆN (Sửa thành chữ viết hoa cho chuẩn)
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View("~/Views/Home/changepassword.cshtml");
        }

        // 2. XỬ LÝ ĐỔI MẬT KHẨU
        [HttpPost]
        public IActionResult ChangePassword(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            // LẤY SESSION "User" (Phải khớp với hàm Login)
            var username = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(username)) return RedirectToAction("Login");

            if (NewPassword != ConfirmPassword)
            {
                TempData["Error"] = "Mật khẩu xác nhận không khớp!";
                return View("~/Views/Home/changepassword.cshtml");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            
            if (user != null)
            {
                var hasher = new PasswordHasher<User>();
                // Kiểm tra mật khẩu cũ đã Hash
                var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, OldPassword);

                if (verify == PasswordVerificationResult.Failed)
                {
                    TempData["Error"] = "Mật khẩu hiện tại không chính xác!";
                    return View("~/Views/Home/changepassword.cshtml");
                }

                // Hash mật khẩu mới trước khi lưu
                user.PasswordHash = hasher.HashPassword(user, NewPassword);
                _context.Update(user);
                _context.SaveChanges();

                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "Lỗi: Không tìm thấy tài khoản!";
            return View("~/Views/Home/changepassword.cshtml");
        }

        // LOGIN (Giữ nguyên nhưng lưu ý Session)
        [HttpPost]
        public IActionResult Login([FromForm] string username, [FromForm] string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return BadRequest("Vui lòng nhập tài khoản và mật khẩu!");

            var user = _context.Users.FirstOrDefault(x => x.Username == username);
            if (user == null) return BadRequest("Tài khoản không tồn tại!");

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (result == PasswordVerificationResult.Success)
            {
                // LƯU SESSION TÊN LÀ "User"
                HttpContext.Session.SetString("User", user.Username);
                return Ok("Đăng nhập thành công!");
            }
            return BadRequest("Mật khẩu không chính xác!");
        }

        // REGISTER (Giữ nguyên của Trường)
        [HttpPost]
        public IActionResult Register(string username, string phone, string email, string password)
        {
            // ... Giữ nguyên code Register của Trường ...
            return Ok("Đăng ký thành công!");
        }
    }
}