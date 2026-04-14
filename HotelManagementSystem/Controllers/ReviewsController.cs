using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _db;

        public ReviewsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult Create(int hotelId, int rating, string comment)
        {
            // 🔒 Manual Auth Check
            if (!User.Identity.IsAuthenticated ||
                User.Identity.AuthenticationType != "UserAuth")
            {
                return RedirectToAction(
                    "Login",
                    "Auth",
                    new { returnUrl = Url.Action("Details", "Hotels", new { id = hotelId }) }
                );
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(userIdClaim.Value);

            // ✅ FIND COMPLETED BOOKING
            var booking = _db.Bookings
                .FirstOrDefault(b =>
                    b.user_id == userId &&
                    b.hotel_id == hotelId &&
                    b.status == "check_out");

            if (booking == null)
            {
                TempData["ReviewError"] =
                    "You must complete a stay before writing a review.";

                return RedirectToAction("Details", "Hotels", new { id = hotelId });
            }

            var review = new Review
            {
                hotel_id = hotelId,
                user_id = userId,
                rating = rating,
                comment = comment,
                booking_id = booking.booking_id  // ✅ REAL booking id
            };

            _db.Reviews.Add(review);
            _db.SaveChanges();

            TempData["ReviewSuccess"] = "Review submitted successfully.";

            return RedirectToAction("Details", "Hotels", new { id = hotelId });
        }
    }
}
