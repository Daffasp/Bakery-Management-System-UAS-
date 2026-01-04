using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Services;

namespace ProjectMongoDB.Controllers
{
    public class AdminController : Controller
    {
        private readonly LoginService _loginService;

        public AdminController(LoginService loginService)
        {
            _loginService = loginService;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrEmpty(role) && role == "admin";
        }

        private string? GetUsername() => HttpContext.Session.GetString("Username");

        public IActionResult ChangePassword()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Password baru dan konfirmasi tidak sama!";
                return View();
            }

            if (newPassword.Length < 6)
            {
                TempData["Error"] = "Password minimal 6 karakter!";
                return View();
            }

            var username = GetUsername();
            var (success, message) = await _loginService.ChangePasswordAsync(username!, oldPassword, newPassword);

            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = message;
            return View();
        }
    }
}
