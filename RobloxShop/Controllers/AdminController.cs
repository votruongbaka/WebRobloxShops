using Microsoft.AspNetCore.Mvc;
using RobloxShop.Data;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Users()
    {
        var list = _context.Users.ToList();
        return View(list);
    }
}