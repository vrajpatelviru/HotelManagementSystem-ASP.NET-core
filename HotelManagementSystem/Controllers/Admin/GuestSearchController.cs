using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/guest_search")]
    public class GuestSearchController : Controller
    {
        private readonly AppDbContext _db;

        public GuestSearchController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("")]
        public IActionResult Index(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return View("~/Views/Admin/GuestSearch/Index.cshtml");

            // 1️⃣ Guests (same as DISTINCT query in PHP)
            var guests = _db.Bookings
                .Where(b => b.guest_name.Contains(search) ||
                            b.guest_phone.Contains(search) ||
                            b.guest_idproof.Contains(search))
                .GroupBy(b => new { b.guest_name, b.guest_phone, b.guest_idproof, b.user_id })
                .Select(g => g.First())
                .ToList();

            var guestNames = guests
                .Select(g => g.guest_name)
                .Distinct()
                .ToList();


            // 2️⃣ Booking history
            var bookings = _db.Bookings
                 .Include(b => b.hotel)
                 .Include(b => b.room)
                 .Where(b => guestNames.Contains(b.guest_name))
                 .OrderByDescending(b => b.check_in)
                 .ToList();


            // 3️⃣ Billing history
            var bills = _db.Billings
                .Include(p => p.booking)
                .ThenInclude(b => b.hotel)
                .Where(p => guestNames.Contains(p.guest_name))
                .OrderByDescending(p => p.bill_date)
                .ToList();


            ViewBag.Guests = guests;
            ViewBag.Bookings = bookings;
            ViewBag.Bills = bills;
            ViewBag.Search = search;

            return View("~/Views/Admin/GuestSearch/Index.cshtml");
        }
    }
}
