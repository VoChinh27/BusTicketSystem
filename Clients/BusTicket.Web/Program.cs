using BusTicket.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký MVC
builder.Services.AddControllersWithViews();

// 2. Đăng ký HttpClient (để ApiGatewayService dùng)
builder.Services.AddHttpClient();

// 3. Đăng ký ApiGatewayService (SỬA LỖI CỦA BẠN TẠI ĐÂY)
builder.Services.AddScoped<ApiGatewayService>();

// 4. Đăng ký Session (để lưu Token sau khi login)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

// 5. Kích hoạt Session (phải đặt trước UseAuthorization)
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();