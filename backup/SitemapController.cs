using Microsoft.AspNetCore.Mvc;

namespace EventSphere.Controllers
{
    public class SitemapController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}


