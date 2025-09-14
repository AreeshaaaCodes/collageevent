using EventSphere.Models;
using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EventsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Events.Include(e => e.Organizer).AsQueryable();
            query = query.Where(e => e.Status == "Approved");

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(e => e.Title.Contains(q) || (e.Description != null && e.Description.Contains(q)));
            }

            var items = await query.OrderBy(e => e.EventDate).ToListAsync();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var evt = await _db.Events
                .Include(e => e.Organizer)
                .Include(e => e.Registrations)
                .Include(e => e.Feedback)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evt == null) return NotFound();
            return View(evt);
        }
    }
}
