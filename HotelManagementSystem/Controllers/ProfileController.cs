using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelManagementSystem.Controllers
{
    [Authorize(AuthenticationSchemes = "UserAuth")]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _db;

        public ProfileController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(userIdClaim);

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.user_id == userId);

            if (user == null)
                return RedirectToAction("Login", "Auth");

            var bookings = await _db.Bookings
                .Include(b => b.hotel)
                .Include(b => b.room)
                .Include(b => b.unit)   
                .Where(b => b.user_id == user.user_id)
                .OrderByDescending(b => b.check_in)
                .AsNoTracking()
                .ToListAsync();


            var billings = await _db.Billings
                .Include(b => b.booking)
                    .ThenInclude(bk => bk.hotel)
                .Where(b => b.user_id == user.user_id)
                .OrderByDescending(b => b.bill_date)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.User = user;
            ViewBag.Bookings = bookings;
            ViewBag.Billings = billings;

            return View();
        }
    }
}
 