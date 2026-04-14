using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/reports")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _db;

        public ReportsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(
            int? hotel_id,
            string? source,
            string? refunded,
            string? reportType,
            int? year,
            string? month,
            DateTime? from,
            DateTime? to)
        {
            ViewBag.Hotels = await _db.Hotels.OrderBy(h => h.name).ToListAsync();

            var query = _db.Billings
                .Include(b => b.booking)
                    .ThenInclude(bk => bk.hotel)
                .AsQueryable();

            if (hotel_id.HasValue)
                query = query.Where(b => b.booking.hotel_id == hotel_id);

            if (!string.IsNullOrEmpty(source))
                query = source == "admin"
                    ? query.Where(b => b.booking.user_id == null)
                    : query.Where(b => b.booking.user_id != null);

            if (!string.IsNullOrEmpty(refunded))
                query = refunded == "yes"
                    ? query.Where(b => b.refund_status == "approved")
                    : query.Where(b => b.refund_status != "approved");

            // DATE FILTER
            if (reportType == "yearly" && year.HasValue)
            {
                query = query.Where(b => b.bill_date.Year == year);
            }
            else if (reportType == "monthly" && !string.IsNullOrEmpty(month))
            {
                var m = DateTime.Parse(month);
                query = query.Where(b =>
                    b.bill_date.Year == m.Year &&
                    b.bill_date.Month == m.Month);
            }
            else if (reportType == "custom" && from.HasValue && to.HasValue)
            {
                if (from > to)
                {
                    ViewBag.Error = "Invalid date range";
                    return View("~/Views/Admin/Reports/Index.cshtml",
                        new List<Models.Billing>());
                }

                query = query.Where(b =>
                    b.bill_date.Date >= from.Value.Date &&
                    b.bill_date.Date <= to.Value.Date);
            }

            var bills = await query
                .OrderByDescending(b => b.bill_date)
                .ToListAsync();

            return View("~/Views/Admin/Reports/Index.cshtml", bills);
        }
    }
}
