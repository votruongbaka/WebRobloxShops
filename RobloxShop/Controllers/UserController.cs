using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;
using RobloxShop.Models;
using System.Linq;

public class UserController : Controller
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }


    // 👉 TRANG THÔNG TIN (Tìm theo Username)
    public IActionResult Profile()
    {
        // 1. Lấy Username từ Session (phải khớp với tên "User" bạn đặt ở hàm Login)
        var username = HttpContext.Session.GetString("User");

        // 2. Nếu không thấy Session, tức là chưa đăng nhập -> Đá ra trang chủ
        if (string.IsNullOrEmpty(username))
        {
            return Redirect("/");
        }

        // 3. Tìm người dùng trong Database dựa trên Username
        // Dùng FirstOrDefault để tránh lỗi nếu không tìm thấy
        var user = _context.Users.FirstOrDefault(x => x.Username == username);

        // 4. Nếu tìm thấy user, trả về View. Nếu không (lỗi hiếm) -> về trang chủ
        if (user == null)
        {
            return Redirect("/");
        }

        return View(user);
    }
    // 👉 LỊCH SỬ MUA
    public IActionResult History(string code)
    {
        var username = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(username)) return Redirect("/");

        var user = _context.Users.FirstOrDefault(x => x.Username == username);

        // Thay return Content bằng TempData
        if (user == null || user.BVCode != code)
        {
            TempData["Error"] = "Mã bảo vệ không chính xác, vui lòng thử lại!";
            return RedirectToAction("Profile"); // Quay lại trang Profile thay vì đi tiếp
        }

        var orders = _context.Orders.Where(x => x.UserId == user.Id).ToList();
        return View(orders);
    }
    [HttpPost]
    public IActionResult ChangeEmail(string email, string code)
    {
        var username = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(username)) return Unauthorized();

        var user = _context.Users.FirstOrDefault(x => x.Username == username);
        if (user == null) return NotFound();

        // KIỂM TRA MÃ BẢO VỆ TRƯỚC (Nếu đã có mã rồi thì bắt buộc phải khớp)
        if (!string.IsNullOrEmpty(user.BVCode) && user.BVCode != code)
        {
            return BadRequest("Mã bảo vệ không chính xác!");
        }

        user.Email = email;
        _context.SaveChanges();
        return Ok();
    }

    [HttpPost]
    public IActionResult SaveBV([FromBody] dynamic data)
    {
        var username = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(username)) return Unauthorized();

        // Lấy mã cũ (để xác nhận) và mã mới từ JSON
        string oldCode = data.GetProperty("oldCode").GetString();
        string newCode = data.GetProperty("newCode").GetString();

        var user = _context.Users.FirstOrDefault(x => x.Username == username);
        if (user == null) return NotFound();

        // Nếu đã có mã bảo vệ cũ, bắt buộc phải nhập đúng mới cho đổi mã mới
        if (!string.IsNullOrEmpty(user.BVCode) && user.BVCode != oldCode)
        {
            return BadRequest("Mã bảo vệ cũ không chính xác!");
        }

        user.BVCode = newCode;
        _context.SaveChanges();
        return Ok();
    }
}