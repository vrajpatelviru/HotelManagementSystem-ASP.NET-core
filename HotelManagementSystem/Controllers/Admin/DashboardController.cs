using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/dashboard")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // ================= HOTELS =================
            ViewBag.TotalHotels = await _db.Hotels.CountAsync();

            // ================= ROOMS =================
            ViewBag.TotalRooms = await _db.RoomUnits.CountAsync();
            ViewBag.AvailableRooms = await _db.RoomUnits
                .CountAsync(u => u.status == "available");

            // ================= BOOKINGS =================
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            ViewBag.TodayBookings = await _db.Bookings
                .CountAsync(b => b.check_in >= today && b.check_in < tomorrow);

            ViewBag.TodayCheckouts = await _db.Bookings
                .CountAsync(b => b.status =="checked_out" &&
                    b.check_out >= today &&
                    b.check_out < tomorrow
                );

            // ================= REFUNDS =================
            ViewBag.PendingRefunds = await _db.Bookings
                .CountAsync(b => b.refund_request == "pending");

            // ================= TOTAL REVENUE =================
            decimal totalRevenue = await _db.Billings
                .Where(b =>
                    b.payment_status == "paid" || b.payment_status == "refunded"
                )
                .SumAsync(b =>
                    b.refund_status == "approved"
                        ? b.cancle_charge
                        : (b.total_amount ?? 0)
                );

            ViewBag.TotalRevenue = totalRevenue;

            // ================= RECENT BOOKINGS =================
            ViewBag.RecentBookings = await _db.Bookings
                .Include(b => b.unit)   
                .OrderByDescending(b => b.booking_id)
                .Take(5)
                .ToListAsync();

            return View("~/Views/Admin/Dashboard/Index.cshtml");
        }
    }
}
