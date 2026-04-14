using HotelManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers.Admin
{
    [Authorize(AuthenticationSchemes = "AdminAuth")]
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _db;

        public FeedbackController(AppDbContext db)
        {
            _db = db;
        }

        // ================= ADMIN VIEW =================
        public IActionResult Index()
        {
            var feedbacks = _db.Feedbacks
                .Include(f => f.user)
                .OrderByDescending(f => f.created_at)
                .ToList();

            return View(feedbacks);
        }

        // ================= ADMIN REPLY =================
        [HttpPost]
        public IActionResult Reply(int id, string admin_response)
        {
            var feedback = _db.Feedbacks.FirstOrDefault(f => f.feedback_id == id);

            if (feedback != null)
            {
                feedback.admin_response = admin_response;
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
