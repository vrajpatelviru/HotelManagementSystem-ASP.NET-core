using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace HotelManagementSystem.Controllers.Admin
{
    [Route("admin")]
    public class AdminAuthController : Controller
    {
        private readonly AppDbContext _db;

        public AdminAuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            return View("~/Views/Admin/Auth/Login.cshtml");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var admin = await _db.Admins.FirstOrDefaultAsync(a => a.email == email);

            // TEMP: plain text password
            if (admin == null || admin.password != password)
            {
                ViewBag.Error = "Invalid Admin Credentials";
                return View("~/Views/Admin/Auth/Login.cshtml");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.admin_id.ToString()),
                new Claim(ClaimTypes.Name, admin.name)
            };

            var identity = new ClaimsIdentity(claims, "AdminAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("AdminAuth", principal);

            return Redirect("/admin/dashboard");
        }

        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("UserAuth");
            await HttpContext.SignOutAsync("AdminAuth");
            return RedirectToAction("Login");
        }

    }
}
