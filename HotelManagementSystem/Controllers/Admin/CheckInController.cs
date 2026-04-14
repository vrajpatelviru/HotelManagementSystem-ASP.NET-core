using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/checkin")]
    public class CheckInController : Controller
    {
        private readonly AppDbContext _db;

        public CheckInController(AppDbContext db)
        {
            _db = db;
        }

        // ===============================
        // SHOW BOOKINGS READY FOR CHECK-IN
        // + SEARCH
        // ===============================
        [HttpGet("")]
        public IActionResult Index(string? search)
        {
            var query = _db.Bookings
                .Include(b => b.unit)
                .Where(b => b.status == "booked");

            // 🔍 SEARCH FILTER
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.booking_id.ToString().Contains(search) ||
                    b.guest_name.Contains(search));
            }

            var bookings = query
                .OrderBy(b => b.check_in)
                .ToList();

            return View("~/Views/Admin/CheckIn/Index.cshtml", bookings);
        }

        // ===============================
        // CHECK-IN ACTION
        // ===============================
        [HttpPost("do")]
        public IActionResult DoCheckIn(int booking_id)
        {
            var booking = _db.Bookings
                .Include(b => b.unit)
                .FirstOrDefault(b => b.booking_id == booking_id);

            if (booking == null)
            {
                TempData["Msg"] = "Booking not found";
                return RedirectToAction("Index");
            }

            booking.status = "checked_in";
            booking.created_at = DateTime.Now;
            _db.SaveChanges();

            TempData["Msg"] = "Guest checked in successfully";
            return RedirectToAction("Index");
        }
    }
}
