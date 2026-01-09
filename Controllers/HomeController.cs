using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using LoginSystem.Models; // Your DbContext namespace
using System.Linq;

namespace LoginSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            // If session is gone (not logged in), redirect to Login
            var userEmail = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            // Fetch user from DB
            var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.FullName = user.FullName;

            // Static placeholder dashboard data
            ViewBag.TotalUsers = 125;
            ViewBag.TotalOrders = 78;
            ViewBag.TotalRevenue = 5600;
            ViewBag.ActiveUsers = 92;

            ViewBag.RecentActivities = new[]
            {
                new { User = "Alice", Action = "Logged in", Date = System.DateTime.Now },
                new { User = "Bob", Action = "Logged out", Date = System.DateTime.Now },
                new { User = "Charlie", Action = "Updated profile", Date = System.DateTime.Now }
            };

            return View();
        }

        // ✅ Privacy action must be INSIDE the class
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
