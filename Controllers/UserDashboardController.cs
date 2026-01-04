using Microsoft.AspNetCore.Mvc;

public class UserDashboardController : Controller
{
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("role");

        if (role != "user")
            return RedirectToAction("Login", "Login");

        return View();
    }
}
