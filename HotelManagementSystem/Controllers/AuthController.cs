using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using BCrypt.Net;
namespace HotelManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // =========================
        // REGISTER
        // =========================
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(
            string name,
            string email,
            string phone,
            string idproof,
            string password,
            string cnfpassword)
        {
            var errors = new List<string>();

            if (password != cnfpassword)
                errors.Add("Passwords do not match");

            if (await _db.Users.AnyAsync(u => u.email == email))
                errors.Add("Email already registered");

            if (errors.Count > 0)
            {
                ViewBag.Errors = errors;
                return View();
            }

            // HASH PASSWORD USING BCRYPT
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                name = name,
                email = email,
                phone = phone,
                id_proof = idproof,
                password = hashedPassword, // HASHED
                role = "user"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // =========================
        // LOGIN
        // =========================
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.password))
            {
                ViewBag.Error = "Invalid Email or Password";
                return View();
            }

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.user_id.ToString()),
                    new Claim(ClaimTypes.Name, user.name),
                    new Claim(ClaimTypes.Email, user.email),
                    new Claim(ClaimTypes.Role, user.role)
                };

            var identity = new ClaimsIdentity(claims, "UserAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("UserAuth", principal);
            // this is for back to privious page 
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }


        // =========================
        // LOGOUT
        // =========================
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("UserAuth");
            await HttpContext.SignOutAsync("AdminAuth");
            return RedirectToAction("Login");
        }



        // =====================
        // FORGOT PASSWORD
        // =====================
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null)
            {
                ViewBag.Error = "Email not found";
                return View();
            }

            int otp = new Random().Next(100000, 999999);

            HttpContext.Session.SetString("reset_email", email);
            HttpContext.Session.SetInt32("reset_otp", otp);

            // ⚠️ TESTING ONLY (like your PHP)
            return RedirectToAction("VerifyOtp", new { otp });
        }

        // =====================
        // VERIFY OTP
        // =====================
        [HttpGet]
        public IActionResult VerifyOtp(int? otp)
        {
            if (HttpContext.Session.GetString("reset_email") == null)
                return RedirectToAction("ForgotPassword");

            ViewBag.TestOtp = otp; // testing only
            return View();
        }

        [HttpPost]
        public IActionResult VerifyOtp(string otp)
        {
            var sessionOtp = HttpContext.Session.GetInt32("reset_otp");

            if (sessionOtp == null || otp != sessionOtp.ToString())
            {
                ViewBag.Error = "Invalid OTP";
                return View();
            }

            return RedirectToAction("ResetPassword");
        }

        // =====================
        // RESET PASSWORD
        // =====================
        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (HttpContext.Session.GetString("reset_email") == null)
                return RedirectToAction("ForgotPassword");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string password)
        {
            var email = HttpContext.Session.GetString("reset_email");

            if (email == null)
                return RedirectToAction("ForgotPassword");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.email == email);
            if (user == null)
                return RedirectToAction("ForgotPassword");

            // 🔐 HASH NEW PASSWORD
            user.password = BCrypt.Net.BCrypt.HashPassword(password);

            await _db.SaveChangesAsync();

            HttpContext.Session.Remove("reset_email");
            HttpContext.Session.Remove("reset_otp");

            ViewBag.Success = "Password updated successfully! Redirecting to login...";

            return View();
        }

    }
}
