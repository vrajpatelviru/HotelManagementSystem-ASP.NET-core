using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/payments")]
    public class PaymentsController : Controller
    {
        private readonly AppDbContext _db;

        public PaymentsController(AppDbContext db)
        {
            _db = db;
        }

        //get admin payments
        [HttpGet("")]

        public IActionResult Index(int? hotel_id, string? type, string? status, DateTime? from,DateTime? to)
        {
            //dropdown of hotels
            ViewBag.Hotels = _db.Hotels
                .OrderBy(h => h.name)
                .ToList();

            //base query
            var query = _db.Billings
                .Include(b => b.booking)
                .ThenInclude(bk => bk.hotel)
                .AsQueryable();

            // filters
            if (hotel_id.HasValue)
            {
                query = query.Where(b => b.booking.hotel_id == hotel_id);
            }

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(b => b.payment_type == type);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(b => b.payment_status == status);
            }

            if(from.HasValue && to.HasValue)
            {
                if(from > to)
                {
                    ViewBag.Error = "Invalid Data Range";
                    return View("~/Views/Admin/Payments/Index.cshtml", new List<Models.Billing>());
                }

                query = query.Where(b => b.bill_date.Date >= from.Value.Date && 
                                        b.bill_date.Date <= to.Value.Date);
            }

            var payments = query
                .OrderByDescending(b => b.bill_date)
                .ToList();

            return View("~/Views/Admin/Payments/Index.cshtml", payments);
        }
    }
}
