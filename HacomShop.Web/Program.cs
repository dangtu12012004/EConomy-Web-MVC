using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using HacomShop.Web.Data;
using HacomShop.Web.Interfaces;
using HacomShop.Web.Models;
using HacomShop.Web.Repositories;
using HacomShop.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaulMiami.AspNetCore.Mvc.Recaptcha;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Database
builder.Services.AddDbContext<HacomDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký Repository
builder.Services.AddScoped<ISanPhamRepository, SanPhamRepository>();
builder.Services.AddScoped<ILoaiSanPhamRepository, LoaiSanPhamRepository>();
builder.Services.AddScoped<IDanhMucRepository, DanhMucRepository>();
builder.Services.AddScoped<IDonViTinhRepository, DonViTinhRepository>();
builder.Services.AddScoped<IChucVuRepository, ChucVuRepository>();
builder.Services.AddScoped<INhanVienRepository, NhanVienRepository>();
builder.Services.AddScoped<INhaCungCapRepository, NhaCungCapRepository>();
builder.Services.AddScoped<IKhoRepository, KhoRepository>();
builder.Services.AddScoped<IHangSanXuatRepository, HangSanXuatRepository>();
builder.Services.AddScoped<IPhieuNhapKhoRepository, PhieuNhapKhoRepository>();
builder.Services.AddScoped<IDonHangRepository, DonHangRepository>();
builder.Services.AddScoped<IHoaDonRepository, HoaDonRepository>();
builder.Services.AddScoped<IPhieuXuatKhoRepository, PhieuXuatKhoRepository>();
builder.Services.AddScoped<IKhuyenMaiRepository, KhuyenMaiRepository>();
builder.Services.AddHttpClient<IGHNRepository, GHNRepository>();
builder.Services.AddScoped<IAnhSanPhamRepository, AnhSanPhamRepository>();
builder.Services.AddScoped<IThongSoKyThuatRepository, ThongSoKyThuatRepository>();
builder.Services.AddScoped<IDanhGiaSanPhamRepository, DanhGiaSanPhamRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<ISliderRepository, SliderRepository>();
builder.Services.AddScoped<IVNPayRepository, VNPayRepository>();
builder.Services.AddHostedService<OrderCleanupService>();
builder.Services.AddScoped<IPhieuGiaoHangRepository, PhieuGiaoHangRepository>();
builder.Services.AddScoped<IDonViVanChuyenRepository, DonViVanChuyenRepository>();
builder.Services.AddScoped<IPhieuNhapLaiRepository, PhieuNhapLaiRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IBaoHanhRepository, BaoHanhRepository>();
builder.Services.AddScoped<ITiepNhanBaoHanhRepository, TiepNhanBaoHanhRepository>();
builder.Services.AddScoped<IPhieuSuaChuaDichVuRepository, PhieuSuaChuaDichVuRepository>();
builder.Services.AddScoped<IPhieuXuatTraBaoHanhRepository, PhieuXuatTraBaoHanhRepository>();
builder.Services.AddScoped<IKiemKeRepository, KiemKeRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IThanhLyRepository, ThanhLyRepository>();
builder.Services.AddScoped<IHoaDonSuaChuaRepository, HoaDonSuaChuaRepository>();
builder.Services.AddScoped<IBaoCaoRepository, BaoCaoRepository>();
builder.Services.AddTransient<SystemService>();

builder.Services.AddHttpContextAccessor();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cấu hình Identity cho Khách hàng và Admin (Đã thêm AddRoles)
builder.Services.AddIdentity<AppUserModel, IdentityRole>()
    .AddEntityFrameworkStores<HacomDbContext>()
    .AddDefaultTokenProviders()
    .AddRoles<IdentityRole>();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings.
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});

builder.Services.AddRecaptcha(options =>
{
    options.SiteKey = builder.Configuration["Recaptcha:SiteKey"];
    options.SecretKey = builder.Configuration["Recaptcha:SecretKey"];
});

// ĐIỀU HƯỚNG ĐĂNG NHẬP VÀ CẤU HÌNH COOKIE GỘP CHUNG
builder.Services.ConfigureApplicationCookie(options =>
{
    // Đặt tên Cookie và thời gian sống
    options.Cookie.Name = "HacomAuthCookie";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Đặt 60 phút cho cân bằng
    options.SlidingExpiration = true;

    // Đường dẫn mặc định (sẽ bị ghi đè bởi event bên dưới tùy vào URL)
    options.LoginPath = "/dang-nhap";
    options.AccessDeniedPath = "/Account/AccessDenied";

    // Điều hướng thông minh: Phân luồng Admin và Khách hàng
    options.Events.OnRedirectToLogin = context =>
    {
        string returnUrl = context.Request.Path + context.Request.QueryString;

        if (context.Request.Path.StartsWithSegments("/Admin"))
        {
            // Ép về form Login của Admin
            context.Response.Redirect("/Admin/Account/Login?returnUrl=" + returnUrl);
        }
        else
        {
            // Ép về form Login của Khách hàng
            context.Response.Redirect("/dang-nhap?returnUrl=" + returnUrl);
        }
        return Task.CompletedTask;
    };

    // Điều hướng khi bị từ chối quyền (Access Denied)
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/Admin"))
        {
            context.Response.Redirect("/Admin/Account/AccessDenied");
        }
        else
        {
            context.Response.Redirect("/Account/AccessDenied");
        }
        return Task.CompletedTask;
    };
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<AppUserModel>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Tạo Role Admin nếu chưa có
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Tạo tài khoản Admin tối cao
        string adminUser = "admin_hacom";
        string adminEmail = "admin@hacom.com";
        var user = await userManager.FindByNameAsync(adminUser);

        if (user == null)
        {
            var newUser = new AppUserModel
            {
                UserName = adminUser,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createAdmin = await userManager.CreateAsync(newUser, "Admin@123");
            if (createAdmin.Succeeded)
            {
                await userManager.AddToRoleAsync(newUser, "Admin");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi xảy ra khi Seed Data.");
    }
}

app.Run();