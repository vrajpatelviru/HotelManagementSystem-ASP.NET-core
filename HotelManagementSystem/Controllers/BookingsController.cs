using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HotelManagementSystem.Controllers
{
    [Authorize(AuthenticationSchemes = "UserAuth")]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _db;

        public BookingsController(AppDbContext db)
        {
            _db = db;
        }

        // ==============================
        // GET: /Bookings/Create
        // ==============================
        public async Task<IActionResult> Create(int hotelId, int roomId)
        {
            if (hotelId <= 0 || roomId <= 0)
                return RedirectToAction("Index", "Home");

            ViewBag.Hotel = await _db.Hotels.FindAsync(hotelId);
            ViewBag.Room = await _db.Rooms.FindAsync(roomId);
            ViewBag.AvailableUnits = await _db.RoomUnits
                .Where(u => u.hotel_id == hotelId
                         && u.room_id == roomId
                         && u.status == "available")
                .ToListAsync();

            // ✅ CREATE ONE BOOKING OBJECT
            Booking booking = new Booking
            {
                hotel_id = hotelId,
                room_id = roomId
            };

            // ✅ AUTO-FILL USER DETAILS
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userIdClaim))
            {
                int userId = int.Parse(userIdClaim);
                var user = await _db.Users.FindAsync(userId);

                if (user != null)
                {
                    booking.user_id = user.user_id;
                    booking.guest_name = user.name;
                    booking.guest_phone = user.phone;
                    booking.guest_idproof = user.id_proof;
                }
            }

            // ✅ RETURN THE FILLED OBJECT
            return View(booking);
        }


        // ==============================
        // POST: /Bookings/Create
        // ==============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            // 🔁 Reload data for view
            ViewBag.Hotel = await _db.Hotels.FindAsync(booking.hotel_id);
            ViewBag.Room = await _db.Rooms.FindAsync(booking.room_id);
            ViewBag.AvailableUnits = await _db.RoomUnits
                .Where(u => u.hotel_id == booking.hotel_id
                         && u.room_id == booking.room_id
                         && u.status == "available")
                .ToListAsync();

            if (!ModelState.IsValid)
                return View(booking);

            if (booking.check_out <= booking.check_in)
            {
                ModelState.AddModelError("", "Check-out must be after check-in.");
                return View(booking);
            }

            // ✅ GET LOGGED-IN USER ID (FIX)
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return RedirectToAction("Login", "Auth");
            }

            int userId = int.Parse(userIdClaim);


            // 🔍 Validate unit
            var unit = await _db.RoomUnits
                .Where(u => u.hotel_id == booking.hotel_id
                         && u.room_id == booking.room_id
                         && u.status == "available")
                .OrderBy(u => u.unit_id) // FIFO allocation
                .FirstOrDefaultAsync();

            if (unit == null)
            {
                ModelState.AddModelError("", "No rooms available for this room type.");
                return View(booking);
            }


            // 💰 Calculate price
            var room = await _db.Rooms.FindAsync(booking.room_id);
            int nights = (booking.check_out.Value - booking.check_in.Value).Days;
            if (nights <= 0) nights = 1;

            decimal totalAmount = room.price * nights;

            // ==============================
            // SAVE BOOKING
            // ==============================
            booking.user_id = userId;                  // ✅ FIX
            booking.unit_id = unit.unit_id;
            booking.room_number = unit.room_number;
            booking.total_amount = totalAmount;
            booking.status = "booked";
            booking.payment_type = "online";
            booking.refund_request = "none";
            booking.created_at = DateTime.Now;

            _db.Bookings.Add(booking);

            // ==============================
            // SAVE BILLING
            // ==============================
            var billing = new Billing
            {
                user_id = userId,                       // ✅ FIX
                booking = booking,
                guest_name = booking.guest_name,
                room_number = booking.room_number,
                total_amount = totalAmount,
                payment_type = "online",
                payment_status = "paid",
                bill_date = DateTime.Now,
                refund_amount = 0,
                cancle_charge = 0,
                refund_status = "available"             // user booking
            };

            _db.Billings.Add(billing);

            // 🔒 Lock room
            unit.status = "booked";

            await _db.SaveChangesAsync();

            return RedirectToAction(
                "UserBill",
                "Billing",
                new { bookingId = booking.booking_id }
            );
        }
    }
}
