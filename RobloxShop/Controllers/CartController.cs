using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

public class CartController : Controller
{
    private readonly AppDbContext _context;
    public CartController(AppDbContext context)
    {
        _context = context;
    }
    // Trang giỏ hàng
    public IActionResult Index()
    {
        var user = HttpContext.Session.GetString("User");

        if (string.IsNullOrEmpty(user))
            return Redirect("/");

        var cart = _context.Cart
            .Where(x => x.UserEmail == user)
            .ToList();

        return View(cart);
    }

    // Thêm sản phẩm vào giỏ
    public IActionResult AddToCart(string id, string name, int price, string image)
    {
        var user = HttpContext.Session.GetString("User");

        if (string.IsNullOrEmpty(user))
        {
            TempData["Error"] = "Vui lòng đăng nhập!";
            return Redirect("/");
        }

        var item = _context.Cart
            .FirstOrDefault(x => x.UserEmail == user && x.ProductId == id);

        if (item != null)
        {
            item.Quantity++;
        }
        else
        {
            _context.Cart.Add(new CartItem
            {
                UserEmail = user,
                ProductId = id,
                ProductName = name,
                Price = price,
                Image = image,
                Quantity = 1
            });
        }

        _context.SaveChanges();

        return Redirect(Request.Headers["Referer"].ToString());
    }

    // Xóa sản phẩm
    public IActionResult Remove(string id)
    {
        var user = HttpContext.Session.GetString("User");

        var item = _context.Cart
            .FirstOrDefault(x => x.ProductId == id && x.UserEmail == user);

        if (item != null)
        {
            _context.Cart.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // =========================
    // SESSION HELPER
    // =========================

    public int GetCartCount()
    {
        var user = HttpContext.Session.GetString("User");

        if (string.IsNullOrEmpty(user))
            return 0;

        return _context.Cart
            .Where(x => x.UserEmail == user)
            .Sum(x => x.Quantity);
    }
}
