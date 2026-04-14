using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelManagementSystem.Controllers
{
    [Authorize(AuthenticationSchemes = "UserAuth")]
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _db;

        public FeedbackController(AppDbContext db)
        {
            _db = db;
        }

        // ================= CREATE FEEDBACK =================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string message)
        {
            if (!User.Claims.Any())
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(
                User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value
            );

            Feedback feedback = new Feedback
            {
                user_id = userId,
                message = message
            };

            _db.Feedbacks.Add(feedback);
            _db.SaveChanges();

            TempData["Success"] = "Thank you for your feedback!";
            return RedirectToAction("Create");
        }

        // ================= USER FEEDBACK LIST =================
        public IActionResult MyFeedback()
        {
            if (!User.Claims.Any())
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(
                User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value
            );

            var feedbacks = _db.Feedbacks
                .Where(f => f.user_id == userId)
                .OrderByDescending(f => f.created_at)
                .ToList();

            return View(feedbacks);
        }
    }
}
