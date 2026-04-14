using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    public class RoomsController : Controller
    {
        private readonly AppDbContext _db;

        public RoomsController(AppDbContext db)
        {
            _db = db;
        }

        // ================= INDEX PAGE =================
       

        [Route("admin/rooms")]
        public IActionResult Index(int? hotel_id)
        {
            ViewBag.Hotels = _db.Hotels.ToList();

            if (hotel_id != null)
            {
                ViewBag.SelectedHotel = hotel_id;

                ViewBag.Rooms = _db.Rooms
                    .Where(r => r.hotel_id == hotel_id)
                    .ToList();
            }
            else
            {
                ViewBag.Rooms = new List<Room>();
            }

            return View("~/Views/Admin/Rooms/Index.cshtml");
        }

    // ================= ADD ROOM =================
    [HttpPost]
        [Route("admin/rooms/add")]
        public IActionResult Add(int hotel_id, string type_name,
            decimal price, int capacity, int total_room,
            int maintenance_room, IFormFile room_image)
        {
            if (hotel_id == 0 || string.IsNullOrWhiteSpace(type_name)
                || price <= 0 || capacity <= 0 || total_room <= 0)
            {
                TempData["Msg"] = "All fields are required.";
                return RedirectToAction("Index");
            }

            string imageName = "";

            if (room_image != null && room_image.Length > 0)
            {
                string uploadPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads/rooms");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                imageName = Guid.NewGuid() + Path.GetExtension(room_image.FileName);

                string filePath = Path.Combine(uploadPath, imageName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    room_image.CopyTo(stream);
                }
            }

            var room = new Room
            {
                hotel_id = hotel_id,
                type_name = type_name,
                price = price,
                capacity = capacity,
                total_room = total_room,
                maintenance_room = maintenance_room,
                booked_room = 0,
                room_image = imageName
            };

            _db.Rooms.Add(room);
            _db.SaveChanges();

            int newRoomId = room.room_id;

            int lastRoomNumber = _db.RoomUnits
                .Where(x => x.hotel_id == hotel_id)
                .Select(x => x.room_number)
                .DefaultIfEmpty(0)
                .Max();

            int start = lastRoomNumber + 1;

            for (int i = 0; i < total_room; i++)
            {
                _db.RoomUnits.Add(new RoomUnit
                {
                    hotel_id = hotel_id,
                    room_id = newRoomId,
                    room_number = start + i,
                    status = "available",
                    created_at = DateTime.Now,
                    updated_at = DateTime.Now
                });
            }

            _db.SaveChanges();

            TempData["Msg"] = "Room added successfully.";
            return RedirectToAction("Index");
        }

        // ================= UPDATE ROOM =================
        [HttpPost]
        [Route("admin/rooms/update")]
        public IActionResult Update(int room_id, string type_name,
            decimal price, int capacity)
        {
            var room = _db.Rooms.Find(room_id);

            if (room == null)
            {
                TempData["Msg"] = "Room not found.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrWhiteSpace(type_name))
                room.type_name = type_name;

            if (price > 0)
                room.price = price;

            if (capacity > 0)
                room.capacity = capacity;

            _db.SaveChanges();

            TempData["Msg"] = "Room updated successfully.";
            return RedirectToAction("Index");
        }

        // ================= DELETE ROOM =================
        [HttpPost]
        [Route("admin/rooms/delete")]
        public IActionResult Delete(int room_id)
        {
            var room = _db.Rooms.Find(room_id);

            if (room == null)
            {
                TempData["Msg"] = "Room not found.";
                return RedirectToAction("Index");
            }

            // 🚫 Prevent delete if booking exists
            bool hasBooking = _db.Bookings.Any(b => b.room_id == room_id);

            if (hasBooking)
            {
                TempData["Msg"] = "Cannot delete. Booking exists.";
                return RedirectToAction("Index");
            }

            // Delete RoomUnits
            var units = _db.RoomUnits
                .Where(u => u.room_id == room_id)
                .ToList();

            _db.RoomUnits.RemoveRange(units);

            // Delete Image
            if (!string.IsNullOrEmpty(room.room_image))
            {
                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads/rooms",
                    room.room_image);

                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _db.Rooms.Remove(room);
            _db.SaveChanges();

            TempData["Msg"] = "Room deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}