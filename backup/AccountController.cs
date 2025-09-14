using EventSphere.Models;
using EventSphere.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                TempData["Info"] = "All fields are required.";
                return View();
            }
            var exists = await _db.Users.AnyAsync(u => u.Email == email);
            if (exists)
            {
                TempData["Info"] = "Email already registered.";
                return View();
            }
            var user = new User { FirstName = firstName, LastName = lastName, Email = email, Role = "Student", Status = "Approved" };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            Response.Cookies.Append("role", "Student", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(7) });
            TempData["Success"] = "Registration successful. You are logged in as Student.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Info"] = "Email is required.";
                return View();
            }
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                TempData["Info"] = "User not found.";
                return View();
            }
            Response.Cookies.Append("role", user.Role == "Admin" ? "Admin" : user.Role == "Organizer" ? "Organizer" : "Student", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(7) });
            TempData["Success"] = $"Logged in as {user.Role}.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("role");
            TempData["Success"] = "Logged out.";
            return RedirectToAction("Index", "Home");
        }
    }
}


