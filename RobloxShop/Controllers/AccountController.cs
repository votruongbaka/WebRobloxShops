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

        // Constructor để inject AppDbContext
        
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // 1. HIỆN GIAO DIỆN ĐỔI MẬT KHẨU
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View("~/Views/Home/changepassword.cshtml");
        }
        [HttpPost]
public IActionResult Buy(int accountId)
{
    // 1. Kiểm tra đăng nhập
    var username = HttpContext.Session.GetString("User");
    if (string.IsNullOrEmpty(username)) return BadRequest("Bạn cần đăng nhập để mua!");

    // 2. Lấy thông tin User và Account từ Database
    var user = _context.Users.FirstOrDefault(u => u.Username == username);
    var acc = _context.Accounts.FirstOrDefault(a => a.Id == accountId);

    if (acc == null || acc.IsSold) return BadRequest("Tài khoản này đã bán hoặc không tồn tại!");
    if (user == null) return BadRequest("Lỗi người dùng!");

    // 3. KIỂM TRA SỐ DƯ
    if (user.Balance < acc.Price)
    {
        return BadRequest("Số dư không đủ! Vui lòng nạp thêm tiền.");
    }

    // 4. THỰC HIỆN GIAO DỊCH (Sử dụng Transaction để đảm bảo an toàn)

    // Lưu ý: Đảm bảo rằng AppDbContext của bạn đã được cấu hình để hỗ trợ Transaction (thường thì EF Core đã hỗ trợ sẵn)
    using (var transaction = _context.Database.BeginTransaction())
    {
        try
        {
            user.Balance -= acc.Price; // Trừ tiền user
            acc.IsSold = true;        // Đánh dấu acc đã bán

            _context.SaveChanges();
            transaction.Commit();

            return Ok(new { 
                message = "Mua thành công!", 
                accountInfo = $"Tài khoản: {acc.Username} | Mật khẩu: {acc.Password}" 
            });
        }
        catch (Exception)
        {
            transaction.Rollback();
            return BadRequest("Lỗi hệ thống trong quá trình thanh toán.");
        }
    }
}

        // 2. XỬ LÝ ĐỔI MẬT KHẨU
        [HttpPost]
        public IActionResult ChangePassword(string OldPassword, string NewPassword, string ConfirmPassword)
        {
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
                var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, OldPassword);

                if (verify == PasswordVerificationResult.Failed)
                {
                    TempData["Error"] = "Mật khẩu hiện tại không chính xác!";
                    return View("~/Views/Home/changepassword.cshtml");
                }

                user.PasswordHash = hasher.HashPassword(user, NewPassword);
                _context.Update(user);
                _context.SaveChanges();

                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "Lỗi: Không tìm thấy tài khoản!";
            return View("~/Views/Home/changepassword.cshtml");
        }

        // 3. HIỂN THỊ DANH SÁCH ACC THEO DANH MỤC (VÍ DỤ: BLOX FRUIT)
        [HttpGet]
        public IActionResult Category(int id)
        {
            var accounts = _context.Accounts
                                   .Where(a => a.CategoryId == id && !a.IsSold)
                                   .ToList();

            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            ViewBag.CategoryName = category != null ? category.Name : "Danh mục tài khoản";

            return View(accounts); 
        }

        // 4. XEM CHI TIẾT MỘT ACC (ĐÃ XÓA TRÙNG LẶP)
        [HttpGet]
        public IActionResult Details(int id)
        {
            var acc = _context.Accounts.FirstOrDefault(a => a.Id == id);
            if (acc == null) return NotFound();

            return View(acc);
        }

        // 5. ĐĂNG NHẬP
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
                HttpContext.Session.SetString("User", user.Username);
                return Ok("Đăng nhập thành công!");
            }
            return BadRequest("Mật khẩu không chính xác!");
        }

        // 6. ĐĂNG KÝ
        [HttpPost]
        public IActionResult Register(string username, string phone, string email, string password)
        {
            // Code xử lý Register của bạn ở đây...
            return Ok("Đăng ký thành công!");
        }
    }
}