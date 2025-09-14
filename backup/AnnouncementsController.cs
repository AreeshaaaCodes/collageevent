using EventSphere.Models;
using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AnnouncementsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _db.Announcements.OrderByDescending(a => a.CreatedOn).ToListAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Items["role"] as string ?? "Visitor";
            if (role != "Admin") return Forbid();
            return View(new Announcement());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Announcement model)
        {
            var role = HttpContext.Items["role"] as string ?? "Visitor";
            if (role != "Admin") return Forbid();
            if (!ModelState.IsValid) return View(model);
            _db.Announcements.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}


