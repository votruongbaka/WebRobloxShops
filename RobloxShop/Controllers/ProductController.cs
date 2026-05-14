using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RobloxShop.Data;
using RobloxShop.Models;

namespace RobloxShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Search(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return View(new List<Product>());

            var keywords = key.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var query = _context.Accounts.AsQueryable();


            foreach (var k in keywords)
            {
                var temp = k.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(x.Username, $"%{temp}%") 
                   
                );
            }

            var result = query.ToList();

            return View("~/Views/Home/Search.cshtml", result);
        }
    }
}