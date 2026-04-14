using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    [Route("admin/reviews")]
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _db;

        public ReviewsController(AppDbContext db)
        {
            _db = db;
        }

        // LIST REVIEWS
        public IActionResult Index()
        {
            var reviews = _db.Reviews
                .Include(r => r.hotel)
                .Include(r => r.user)
                .OrderByDescending(r => r.created_at)
                .ToList();

            return View(reviews);
        }

        // DELETE REVIEW
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var review = _db.Reviews.FirstOrDefault(r => r.review_id == id);

            if (review != null)
            {
                _db.Reviews.Remove(review);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
