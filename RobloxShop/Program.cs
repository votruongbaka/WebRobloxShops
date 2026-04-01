using RobloxShop.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC & HttpContext
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 2. Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Cung cấp bộ nhớ đệm cho Session (THÊM DÒNG NÀY)
builder.Services.AddDistributedMemoryCache();

// 4. Cấu hình Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".RobloxShop.Session"; // Đặt tên riêng để tránh xung đột
});

// 5. Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options => {
    options.LoginPath = "/Account/Login"; // Đường dẫn trang login
    options.LogoutPath = "/Account/Logout";
})
.AddGoogle(options => {
    options.ClientId = "GOOGLE_CLIENT_ID";
    options.ClientSecret = "GOOGLE_CLIENT_SECRET";
})
.AddFacebook(options => {
    options.AppId = "FACEBOOK_APP_ID";
    options.AppSecret = "FACEBOOK_APP_SECRET";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- THỨ TỰ BẮT BUỘC PHẢI NHƯ THẾ NÀY ---
app.UseSession();        // 1. Session phải có trước
app.UseAuthentication(); // 2. Rồi mới đến Xác thực
app.UseAuthorization();  // 3. Cuối cùng là Phân quyền

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();