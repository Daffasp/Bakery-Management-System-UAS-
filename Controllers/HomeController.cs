using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Services;

namespace ProjectMongoDB.Controllers
{
    public class HomeController : Controller
    {
        private readonly MongoDBService _mongoService;

        public HomeController(MongoDBService mongoService)
        {
            _mongoService = mongoService;
        }

        public async Task<IActionResult> Index()
        {
            // Cek apakah sudah login
            var role = HttpContext.Session.GetString("Role");
            
            if (string.IsNullOrEmpty(role))
            {
                // Belum login, redirect ke halaman login
                return RedirectToAction("Index", "Login");
            }

            // Kalau role user, redirect ke UserDashboard
            if (role == "user")
            {
                return RedirectToAction("UserDashboard", "User");
            }

            // Admin bisa akses dashboard
            var mahasiswaList = await _mongoService.GetAsync();
            return View("Home", mahasiswaList);
        }
        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
