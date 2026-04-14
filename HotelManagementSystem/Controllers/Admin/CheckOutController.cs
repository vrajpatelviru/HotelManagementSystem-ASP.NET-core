using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/checkout")]
    public class CheckOutController : Controller
    {
        private readonly AppDbContext _db;

        public CheckOutController(AppDbContext db)
        {
            _db = db;
        }

        // ===============================
        // SHOW CHECKED-IN GUESTS + SEARCH
        // ===============================
        [HttpGet("")]
        public IActionResult Index(string? search)
        {
            var query = _db.Bookings
                .Include(b => b.unit)
                .Where(b => b.status == "checked_in");

            // 🔍 SEARCH BY BOOKING ID OR GUEST NAME
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.booking_id.ToString().Contains(search) ||
                    b.guest_name.Contains(search));
            }

            var bookings = query
                .OrderBy(b => b.check_in)
                .ToList();

            return View("~/Views/Admin/CheckOut/Index.cshtml", bookings);
        }

        // ===============================
        // CHECK-OUT ACTION
        // ===============================
        [HttpPost("do")]
        public IActionResult DoCheckOut(int booking_id)
        {
            var booking = _db.Bookings
                .Include(b => b.unit)
                .FirstOrDefault(b => b.booking_id == booking_id);

            if (booking == null)
            {
                TempData["Msg"] = "Booking Not Found";
                return RedirectToAction("Index");
            }

            booking.status = "check_out";

            //Save actual checkout time in bill
            var bill = _db.Billings
                .FirstOrDefault(b => b.booking_id == booking.booking_id);

            if (bill != null)
            {
                bill.bill_date = DateTime.Now;   // ✅ CHECKOUT AT
            }

            if (booking.unit != null)
                booking.unit.status = "available";

            _db.SaveChanges();

            TempData["Msg"] = "Guest checked out successfully";
            return RedirectToAction("Index");
        }
    }
}
