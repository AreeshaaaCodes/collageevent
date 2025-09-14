using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Items["role"] as string ?? "Visitor";
            if (role == "Visitor") return RedirectToAction("Login", "Account");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Role == (role == "Student" ? "Student" : role));
            if (user == null) return RedirectToAction("Login", "Account");

            var registrations = await _db.EventRegistrations
                .Include(r => r.Event)
                .Where(r => r.UserId == user.Id && r.Status != "cancelled")
                .OrderByDescending(r => r.RegisteredOn)
                .ToListAsync();

            var saved = await _db.SavedMedias
                .Include(s => s.Gallery)
                .Where(s => s.UserId == user.Id)
                .OrderByDescending(s => s.SavedOn)
                .ToListAsync();

            var notifications = await _db.Notifications
                .Where(n => n.UserId == user.Id)
                .OrderByDescending(n => n.CreatedOn)
                .Take(10)
                .ToListAsync();

            ViewBag.Registrations = registrations;
            ViewBag.Saved = saved;
            ViewBag.Notifications = notifications;
            return View();
        }
    }
}


