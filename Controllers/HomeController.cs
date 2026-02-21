using Microsoft.AspNetCore.Mvc;

// Handles requests for the Home and About pages
namespace Mission7Assignment.Controllers
{
    public class HomeController : Controller
    {
        // Returns the homepage
        public IActionResult Index() => View();

        // Returns the About/Get to Know Joel page
        public IActionResult About() => View();
    }
}