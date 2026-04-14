using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    public class BillingController : Controller
    {
        private readonly AppDbContext _db;

        public BillingController(AppDbContext db)
        {
            _db = db;
        }

        // ✅ ADMIN INVOICE
        [HttpGet]
        [Route("admin/bill/{bookingId}")]
        public IActionResult Index(int bookingId)
        {
            var bill = _db.Billings
                .Include(b => b.booking)
                    .ThenInclude(bk => bk.hotel)
                .Include(b => b.booking.room)
                .FirstOrDefault(b => b.booking_id == bookingId);

            if (bill == null)
            {
                TempData["Msg"] = "Bill not found";
                return RedirectToAction("Index", "Dashboard");
            }

            return View("~/Views/Admin/Billing/Index.cshtml", bill);
        }
    }
}
