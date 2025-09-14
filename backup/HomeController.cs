using Azure;
using EventSphere.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Privacy() => View();
    public IActionResult About() => View();
    public IActionResult Contact() => View();
    public IActionResult Faqs() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    public IActionResult SwitchRole(string role)
    {
        var allowed = new[] { "Visitor", "Student", "Organizer", "Admin" };
        if (!allowed.Contains(role)) role = "Visitor";

        Response.Cookies.Append("role", role, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });

        TempData["Success"] = $"Role switched to {role}.";
        return RedirectToAction("Index");
    }
}
