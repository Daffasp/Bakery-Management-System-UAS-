using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Models;
using ProjectMongoDB.Services;

namespace ProjectMongoDB.Controllers
{
    public class AdminOrderController : Controller
    {
        private readonly OrderService _orderService;

        public AdminOrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // Helper untuk cek admin
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrEmpty(role) && role == "admin";
        }

        // List All Orders
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            var orders = await _orderService.GetAllAsync();
            var stats = await _orderService.GetStatsAsync();

            ViewBag.TotalOrders = stats.TotalOrders;
            ViewBag.PendingOrders = stats.PendingOrders;
            ViewBag.CompletedOrders = stats.CompletedOrders;
            ViewBag.TotalRevenue = stats.TotalRevenue;

            return View(orders);
        }

        // Order Detail
        public async Task<IActionResult> Details(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();

            return View(order);
        }

        // Update Order Status
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string id, string orderStatus, string paymentStatus)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            await _orderService.UpdateStatusAsync(id, orderStatus, paymentStatus);
            TempData["Success"] = "Status order berhasil diupdate!";

            return RedirectToAction("Details", new { id });
        }

        // Process Order (shortcut)
        [HttpPost]
        public async Task<IActionResult> ProcessOrder(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            await _orderService.UpdateStatusAsync(id, "Processing", "Pending");
            TempData["Success"] = "Order sedang diproses!";

            return RedirectToAction("Index");
        }

        // Complete Order (shortcut)
        [HttpPost]
        public async Task<IActionResult> CompleteOrder(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            await _orderService.UpdateStatusAsync(id, "Completed", "Paid");
            TempData["Success"] = "Order selesai!";

            return RedirectToAction("Index");
        }

        // Cancel Order
        [HttpPost]
        public async Task<IActionResult> CancelOrder(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            var (success, message) = await _orderService.CancelOrderAsync(id);

            if (success)
            {
                TempData["Success"] = message;
            }
            else
            {
                TempData["Error"] = message;
            }

            return RedirectToAction("Index");
        }
    }
}
