using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/guest-search-invoice")]
    public class GuestSearchInvoiceController : Controller
    {
        private readonly AppDbContext _db;

        public GuestSearchInvoiceController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("{bookingId}")]
        public IActionResult Invoice(int bookingId)
        {
            var bill = _db.Billings
                .Include(b => b.booking)
                    .ThenInclude(bk => bk.hotel)
                .Include(b => b.booking.room)
                .FirstOrDefault(b => b.booking_id == bookingId);

            if (bill == null)
                return RedirectToAction("Index", "GuestSearch");

            return View("~/Views/Admin/GuestSearch/Invoice.cshtml", bill);
        }
    }
}
