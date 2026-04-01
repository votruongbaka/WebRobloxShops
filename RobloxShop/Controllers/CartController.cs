using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class CartController : Controller
{
    // Hiển thị trang giỏ hàng
    public IActionResult Index()
    {
        var cart = GetCartItems();
        return View(cart);
    }

    // Chức năng Thêm sản phẩm
    public IActionResult AddToCart(string id, string name, int price, string image)
    {
        var cart = GetCartItems();
        var item = cart.Find(p => p.ProductId == id);

        if (item != null) {
            item.Quantity++;
        } else {
            cart.Add(new CartItem { ProductId = id, ProductName = name, Price = price, Image = image, Quantity = 1 });
        }

        SaveCartSession(cart);
        return RedirectToAction("Index");
    }
 
    public IActionResult Remove(string id)
    {
        var cart = GetCartItems();
        cart.RemoveAll(p => p.ProductId == id);
        SaveCartSession(cart);
        return RedirectToAction("Index");
    }

    // Helper: Lấy giỏ hàng từ Session
    private List<CartItem> GetCartItems() {
    var sessionData = HttpContext.Session.GetString("Cart");
    
    // Nếu chưa có món nào (null), nó sẽ tạo mới một danh sách rỗng []
    // Việc trả về new List<CartItem>() giúp Model ở trang Index không bị Null
    if (string.IsNullOrEmpty(sessionData)) {
        return new List<CartItem>(); 
    }
    
    return JsonSerializer.Deserialize<List<CartItem>>(sessionData);
}

    // Helper: Lưu giỏ hàng vào Session
    private void SaveCartSession(List<CartItem> cart) {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }
}
