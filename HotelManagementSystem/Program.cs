using HotelManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// ================= MVC =================
builder.Services.AddControllersWithViews();

// ================= DATABASE =================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ================= SESSION =================
builder.Services.AddSession();

// ================= AUTHENTICATION (FIXED) =================
builder.Services.AddAuthentication(options =>
{
    // 🔥 IMPORTANT: USER is the DEFAULT scheme
    options.DefaultAuthenticateScheme = "UserAuth";
    options.DefaultChallengeScheme = "UserAuth";
})
.AddCookie("UserAuth", options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Auth/Login";
})
.AddCookie("AdminAuth", options =>
{
    options.LoginPath = "/admin/login";
    options.LogoutPath = "/admin/logout";
    options.AccessDeniedPath = "/admin/login";
});

var app = builder.Build();

// ================= MIDDLEWARE =================
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// ================= ROUTING =================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
