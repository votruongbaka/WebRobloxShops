using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;
using RobloxShop.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;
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
                HttpContext.Session.SetString("Role", user.Role); // Lấy Role từ DB
                return Json(new { success = true, role = user.Role });
            }
            return BadRequest("Mật khẩu không chính xác!");
        }

<<<<<<< HEAD
        // 6. ĐĂNG KÝ
        [HttpPost]
        public IActionResult Register(string username, string phone, string email, string password)
        {
            // Code xử lý Register của bạn ở đây...
            return Ok("Đăng ký thành công!");
=======
        // REGISTER (Giữ nguyên của Trường
        [HttpPost]
        public IActionResult Register(string username, string phone, string email, string password)
        {
            try
            {
                // 1. Kiểm tra đầu vào
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                    return BadRequest("Thiếu thông tin đăng ký!");

                // 2. Kiểm tra trùng
                if (_context.Users.Any(u => u.Username == username))
                    return BadRequest("Tên đăng nhập đã tồn tại!");

                // 3. Tạo User
                var newUser = new User
                {
                    Username = username,
                    Phone = phone,
                    Email = email,
                    Role = "User",
                    Balance = 0 // Gán mặc định là 0
                };

                // 4. Mã hóa mật khẩu
                var hasher = new PasswordHasher<User>();
                newUser.PasswordHash = hasher.HashPassword(newUser, password);

                // 5. LƯU VÀO DATABASE
                _context.Users.Add(newUser);
                _context.SaveChanges(); // Lệnh này sẽ thành công sau khi bạn chạy lệnh SQL ở Bước 2

                return Ok();
            }
            catch (Exception ex)
            {
                // Nếu vẫn lỗi, nó sẽ trả về tin nhắn lỗi cụ thể ở đây
                return BadRequest("Lỗi lưu DB: " + ex.Message);
            }
        }
        // Hàm kiểm tra trùng lặp tài khoản dành cho JavaScript
        [HttpGet]
        public IActionResult CheckUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Json(false);
            }

            // Truy vấn trực tiếp vào Database thông qua _context
            var userExists = _context.Users.Any(u => u.Username.ToLower() == username.ToLower().Trim());

            // Quan trọng: Trả về true nếu TRÙNG (Đỏ), false nếu CHƯA CÓ (Xanh)
            return Json(userExists);
        }

        // 3. GỌI ĐĂNG NHẬP GOOGLE
        public IActionResult LoginWithGoogle()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleResponse")
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        // 4. XỬ LÝ KẾT QUẢ TỪ GOOGLE
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (result.Succeeded)
            {
                var email = result.Principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                var user = _context.Users.FirstOrDefault(u => u.Email == email);

                if (user == null)
                {
                    user = new User
                    {
                        Username = email,
                        Email = email,
                        Role = "User",
                        PasswordHash = "EXTERNAL_AUTH", // Tránh lỗi Format Base-64
                        Balance = 0
                    };
                    _context.Users.Add(user);
                    _context.SaveChanges();
                }

                // PHẢI GÁN CẢ HAI SESSION ĐỂ KHÔNG BỊ ADMINCONTROLLER CHẶN
                HttpContext.Session.SetString("User", user.Username);
                HttpContext.Session.SetString("Role", user.Role ?? "User");


                return RedirectToAction("Index", "Home");
            }
            return BadRequest("Đăng nhập thất bại!");
        }

        // 5. HÀM ĐĂNG XUẤT (Để nút Đăng xuất trong @layout hoạt động)
        public async Task<IActionResult> Logout()
        {
            // Xóa Cookie đăng nhập ngoài
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Xóa sạch Session
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }


        // 6. GỌI ĐĂNG NHẬP FACEBOOK
        public IActionResult LoginWithFacebook()
        {
            var properties = new AuthenticationProperties
            {
                // Sau khi FB xong sẽ nhảy về hàm GoogleResponse xử lý chung hoặc tạo hàm mới
                RedirectUri = Url.Action("GoogleResponse")
            };
            // Thay GoogleDefaults bằng FacebookDefaults
            return Challenge(properties, Microsoft.AspNetCore.Authentication.Facebook.FacebookDefaults.AuthenticationScheme);
>>>>>>> origin/nguyen
        }
    }
}