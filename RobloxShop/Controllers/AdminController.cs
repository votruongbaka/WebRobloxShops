using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;
using RobloxShop.Models;
using Microsoft.AspNetCore.Http; // Để dùng được Session

public class AdminController : Controller
{
    public IActionResult Users()
    {
        var list = _context.Users.ToList();
        return View(list);
    }
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // Kiểm tra quyền Admin nhanh (tránh lặp lại code)
    private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";



    public IActionResult Products()
    {
        var products = _context.Products.ToList();
        // CHỈ VIẾT THẾ NÀY THÔI:
        return View(products);
    }
    // FORM THÊM
    public IActionResult AddProduct()
    {
        return View();
    }

    // XỬ LÝ THÊM
    [HttpPost]
    public IActionResult AddProduct(Product p)
    {
        _context.Products.Add(p);
        _context.SaveChanges();

        return RedirectToAction("Products");
    }

    // XÓA
    [HttpPost]
    public IActionResult DeleteProduct(int id)
    {
        var p = _context.Products.Find(id);

        if (p != null)
        {
            _context.Products.Remove(p);
            _context.SaveChanges();
        }

        return Ok();
    }
}