using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using RobloxShop.Data;

var builder = WebApplication.CreateBuilder(args);

// --- GIỮ NGUYÊN CÁC DỊCH VỤ CỦA BẠN ---

// 1. MVC & HttpContext
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 2. Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Session (Dùng thông số 30 phút và tên Cookie của bạn)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Giữ nguyên 30p theo code cũ
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".RobloxShop.Session";
});

<<<<<<< HEAD
=======
// 4. Authentication (Google & Facebook)
>>>>>>> origin/nguyen
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
<<<<<<< HEAD
.AddCookie(options => {
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
=======
.AddCookie()
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
>>>>>>> origin/nguyen
})
.AddFacebook(options =>
{
    options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
    options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
});

var app = builder.Build();

// --- CẤU HÌNH MIDDLEWARE (Sắp xếp lại thứ tự để không lỗi) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

<<<<<<< HEAD
app.UseSession();        // 1. Session phải có trước
app.UseAuthentication(); // 2. Rồi mới đến Xác thực
app.UseAuthorization();  // 3. Cuối cùng là Phân quyền
=======
// Thứ tự này là bắt buộc để Session và Auth hoạt động cùng nhau
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
>>>>>>> origin/nguyen

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();