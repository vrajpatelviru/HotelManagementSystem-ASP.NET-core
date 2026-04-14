using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers
{
    [Authorize(AuthenticationSchemes = "UserAuth")]
    public class BillingController : Controller
    {
        private readonly AppDbContext _db;

        public BillingController(AppDbContext db)
        {
            _db = db;
        }

        // ✅ USER INVOICE
        public IActionResult UserBill(int bookingId, string? returnUrl)
        {
            var bill = _db.Billings
                .Include(b => b.booking)
                    .ThenInclude(bk => bk.hotel)
                .Include(b => b.booking.room)
                .FirstOrDefault(b => b.booking_id == bookingId);

            if (bill == null)
                return RedirectToAction("Index", "Home");

            // 🔑 IMPORTANT: store returnUrl
            ViewBag.ReturnUrl = string.IsNullOrEmpty(returnUrl)
                ? Url.Action("Index", "Home")   // fallback
                : returnUrl;

            return View("~/Views/Billing/UserBill.cshtml", bill);
        }
    }
}
