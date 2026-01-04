using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Models;
using ProjectMongoDB.Services;

namespace ProjectMongoDB.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService _loginService;

        public LoginController(LoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpGet("/Login")]
        public IActionResult Index()
        {
            // Kalau sudah login, redirect
            var role = HttpContext.Session.GetString("Role");
            if (!string.IsNullOrEmpty(role))
            {
                if (role == "admin") return RedirectToAction("Index", "Home");
                return RedirectToAction("UserDashboard", "User");
            }
            return View("Login");
        }

        [HttpPost("/Login")]
        public async Task<IActionResult> Login(LoginUser request)
        {
            var user = await _loginService.Authenticate(request.Username, request.Password);

            if (user == null)
            {
                ViewBag.Error = "Username atau password salah!";
                return View("Login");
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("FullName", user.FullName ?? user.Username);
            HttpContext.Session.SetString("ProfilePicture", user.ProfilePicture ?? "");

            if (user.Role == "admin")
                return RedirectToAction("Index", "Home");

            if (user.Role == "user")
                return RedirectToAction("UserDashboard", "User");

            return RedirectToAction("Index", "Home");
        }

        [HttpGet("/Register")]
        public IActionResult Register()
        {
            // Kalau sudah login, redirect
            var role = HttpContext.Session.GetString("Role");
            if (!string.IsNullOrEmpty(role))
            {
                if (role == "admin") return RedirectToAction("Index", "Home");
                return RedirectToAction("UserDashboard", "User");
            }
            return View();
        }

        [HttpPost("/Register")]
        public async Task<IActionResult> Register(string username, string password, string confirmPassword, string fullName, string phone, string address)
        {
            // Validasi
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Username dan password wajib diisi!";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Password dan konfirmasi tidak sama!";
                return View();
            }

            if (password.Length < 6)
            {
                ViewBag.Error = "Password minimal 6 karakter!";
                return View();
            }

            var newUser = new LoginUser
            {
                Username = username,
                Password = password,
                FullName = fullName ?? "",
                Phone = phone ?? "",
                Address = address ?? "",
                Role = "user"
            };

            var (success, message) = await _loginService.RegisterAsync(newUser);

            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction("Index");
            }

            ViewBag.Error = message;
            return View();
        }
    }
}
