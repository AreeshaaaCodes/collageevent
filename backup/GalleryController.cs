using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class GalleryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GalleryController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Gallery
        public async Task<IActionResult> Index()
        {
            var items = await _db.Galleries
                .Include(g => g.Event)
                .OrderByDescending(g => g.UploadedOn)
                .ToListAsync();
            return View(items);
        }

        // GET: /Gallery/Event/5
        public async Task<IActionResult> Event(int id)
        {
            var items = await _db.Galleries
                .Where(g => g.EventId == id)
                .OrderByDescending(g => g.UploadedOn)
                .ToListAsync();
            ViewBag.EventId = id;
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Role == "Student");
            if (user == null) return RedirectToAction("Index");
            var exists = await _db.SavedMedias.AnyAsync(s => s.UserId == user.Id && s.GalleryId == id);
            if (!exists)
            {
                _db.SavedMedias.Add(new Models.SavedMedia { UserId = user.Id, GalleryId = id });
                await _db.SaveChangesAsync();
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unsave(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Role == "Student");
            if (user == null) return RedirectToAction("Index");
            var item = await _db.SavedMedias.FirstOrDefaultAsync(s => s.UserId == user.Id && s.GalleryId == id);
            if (item != null)
            {
                _db.SavedMedias.Remove(item);
                await _db.SaveChangesAsync();
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}


