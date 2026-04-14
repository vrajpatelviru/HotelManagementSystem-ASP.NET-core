using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelManagementSystem.Controllers
{
    [Authorize(AuthenticationSchemes = "UserAuth")]
    public class RefundsController : Controller
    {
        private readonly AppDbContext _db;

        public RefundsController(AppDbContext db)
        {
            _db = db;
        }

        // ================= USER: REQUEST REFUND =================
        [HttpGet("Refunds/Request/{id}")]
        public async Task<IActionResult> Request(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var booking = await _db.Bookings.FirstOrDefaultAsync(b =>
                b.booking_id == id &&
                b.user_id == userId &&
                b.status == "booked" &&
                b.refund_request == "none"
            );

            if (booking == null)
                return RedirectToAction("Index", "Profile");

            booking.refund_request = "pending";
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Profile");
        }

        // ================= ADMIN: VIEW PENDING =================
        [Authorize(AuthenticationSchemes = "AdminAuth")]
        [HttpGet("/admin/refunds")]
        public async Task<IActionResult> Index()
        {
            var refunds = await _db.Bookings
                .Include(b => b.hotel)
                .Include(b => b.room)
                .Include(b => b.unit)
                .Where(b => b.refund_request == "pending")
                .ToListAsync();

            return View("~/Views/Admin/Refunds/Index.cshtml", refunds);
        }

        // ================= ADMIN: APPROVE =================
        [Authorize(AuthenticationSchemes = "AdminAuth")]
        [HttpGet("/admin/refunds/approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.billings)
                .Include(b => b.unit)
                .FirstOrDefaultAsync(b =>
                    b.booking_id == id &&
                    b.refund_request == "pending"
                );

            if (booking == null)
                return RedirectToAction("Index");

            decimal total = booking.total_amount ?? 0;
            decimal cancelCharge = total * 0.10m;
            decimal refundAmount = total - cancelCharge;

            // 1️⃣ Update booking
            booking.status = "cancelled";
            booking.refund_request = "approved";

            // 2️⃣ Free room
            if (booking.unit != null)
            {
                booking.unit.status = "available";
            }

            // 3️⃣ GET OR CREATE BILL
            var bill = booking.billings.FirstOrDefault();

            if (bill == null)
            {
                bill = new Billing
                {
                    booking_id = booking.booking_id,
                    user_id = booking.user_id,
                    guest_name = booking.guest_name,
                    room_number = booking.unit != null ? booking.unit.room_number : 0,
                    total_amount = total,
                    payment_type = booking.payment_type,
                    payment_status = "refunded",
                    bill_date = DateTime.Now
                };

                _db.Billings.Add(bill);
            }

            // 4️⃣ UPDATE REFUND DETAILS
            bill.refund_status = "approved";
            bill.refund_amount = refundAmount;
            bill.cancle_charge = cancelCharge;
            bill.payment_status = "refunded";
            bill.bill_date = DateTime.Now;

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }


        // ================= ADMIN: REJECT =================
        [Authorize(AuthenticationSchemes = "AdminAuth")]
        [HttpGet("/admin/refunds/reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.billings)
                .FirstOrDefaultAsync(b =>
                    b.booking_id == id &&
                    b.refund_request == "pending"
                );

            if (booking == null)
                return RedirectToAction("Index");

            booking.refund_request = "rejected";

            var bill = booking.billings.FirstOrDefault();
            if (bill != null)
            {
                bill.refund_status = "rejected";
                bill.refund_amount = 0;
                bill.cancle_charge = 0;
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
