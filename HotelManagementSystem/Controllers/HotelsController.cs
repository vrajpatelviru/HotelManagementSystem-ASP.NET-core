using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers
{
    
    public class HotelsController : Controller
    {
        private readonly AppDbContext _db;

        public HotelsController(AppDbContext db)
        {
            _db = db;
        }

        // ================= HOTEL DETAILS =================
        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _db.Hotels
                .FirstOrDefaultAsync(h => h.hotel_id == id);

            if (hotel == null)
                return NotFound();

            var rooms = await _db.Rooms
                .Where(r => r.hotel_id == id)
                .ToListAsync();

            var availableUnits = await _db.RoomUnits
                .Where(u => u.hotel_id == id && u.status == "available")
                .GroupBy(u => u.room_id)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            ViewBag.AvailableUnits = availableUnits;

            // REVIEWS
            var reviews = await _db.Reviews
                .Include(r => r.user)
                .Where(r => r.hotel_id == id)
                .OrderByDescending(r => r.created_at)
                .ToListAsync();

            ViewBag.Reviews = reviews;
            ViewBag.ReviewCount = reviews.Count;
            ViewBag.AvgRating = reviews.Any()
                ? Math.Round(reviews.Average(r => r.rating), 1)
                : 0;

            return View((hotel, rooms));
        }

        // ================= HOTEL LIST =================
        public async Task<IActionResult> List(string? location, string? check_in, string? check_out)
        {
            IQueryable<Hotel> query = _db.Hotels;

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(h => h.location == location);
            }

            ViewBag.Location = location;
            ViewBag.CheckIn = check_in;
            ViewBag.CheckOut = check_out;

            return View(await query.ToListAsync());
        }
    }
}
