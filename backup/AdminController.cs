using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext _db)
        {
            //_db = _db;
        }

        public async Task<IActionResult> Dashboard()
        {
            var role = HttpContext.Items["role"] as string ?? "Visitor";
            if (role != "Admin") return Forbid();

            var totalUsers = await _db.Users.CountAsync();
            var totalEvents = await _db.Events.CountAsync();
            var pendingEvents = await _db.Events.CountAsync(e => e.Status == "Pending");
            var totalRegistrations = await _db.EventRegistrations.CountAsync();
            var totalFeedback = await _db.Feedbacks.CountAsync();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalEvents = totalEvents;
            ViewBag.PendingEvents = pendingEvents;
            ViewBag.TotalRegistrations = totalRegistrations;
            ViewBag.TotalFeedback = totalFeedback;
            return View();
        }
    }
}


