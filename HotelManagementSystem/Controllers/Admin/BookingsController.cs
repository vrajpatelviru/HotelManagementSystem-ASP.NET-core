using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _db;
        public BookingsController(AppDbContext db)
        {
            _db = db;
        }

        [Route("admin/bookings")]
        public IActionResult Index(int? hotel_id, int? room_id, int? unit_id)
        {
            ViewBag.Hotels = _db.Hotels.ToList();

            if (hotel_id != null) {
                ViewBag.Rooms = _db.Rooms.Where(r => r.hotel_id == hotel_id).ToList();
            }

            if (room_id != null)
            {
                ViewBag.Units = _db.RoomUnits
                    .Where(u => u.room_id == room_id && u.status == "available").ToList();
            }
            ViewBag.SelectedHotel = hotel_id;
            ViewBag.SelectedRoom = room_id;
            ViewBag.SelectedUnit = unit_id;

            return View("~/Views/Admin/Bookings/Index.cshtml");
        }
        // Conform booking 
        [HttpPost]
        [Route("admin/booking/add")]
        public IActionResult Add(int hotel_id, int room_id, int unit_id, string guest_name, string guest_phone, string guest_idproof,
            DateTime check_in, DateTime check_out, string payment_type)
        {
            //match if guest is exist or not

            var user = _db.Users.FirstOrDefault(u => u.phone == guest_phone || u.name == guest_name || u.id_proof == guest_idproof);
            int? userId = user?.user_id;

            //get room number from unit
            var unit = _db.RoomUnits.FirstOrDefault(u => u.unit_id == unit_id);
            if(unit == null)
            {
                TempData["Msg"] = "Room unit not found";
                return RedirectToAction("Index");
            }
            int roomNumber = unit.room_number;

            // get room price
            var room = _db.Rooms.FirstOrDefault(r => r.room_id == room_id);
            decimal price = room?.price ?? 0;

            // calculate total amount
            int days = (int)(check_out - check_in).TotalDays;
            if (days <= 0) days = 1;
            decimal totalAmount = price * days;

            // Insert Booking
            var booking = new Booking
            {
                user_id = userId,
                hotel_id = hotel_id,
                room_id = room_id,
                unit_id = unit_id,
                guest_name = guest_name,
                guest_idproof = guest_idproof,
                guest_phone = guest_phone,
                check_in = check_in,
                check_out = check_out,
                status = "checked_in",
                payment_type = payment_type,
                total_amount = totalAmount,
                room_number = roomNumber,
                refund_request = "none"
            };
            _db.Bookings.Add(booking);
            _db.SaveChanges();

            // add billing
            var bill = new Billing
            {
                booking_id = booking.booking_id,
                user_id = userId,
                guest_name = guest_name,
                room_number = unit.room_number,
                total_amount = totalAmount,
                payment_type = payment_type,
                payment_status = "paid",
                bill_date = DateTime.Now,
                refund_amount = 0,
                cancle_charge = 0,
                refund_status = "not_available"

            };

            _db.Billings.Add(bill);
            //update unit status
            unit.status = "booked";
            _db.SaveChanges();

            TempData["Msg"] = "Booking is done successfully";
            return Redirect($"/admin/Bill/{booking.booking_id}");

        }


    }
}
