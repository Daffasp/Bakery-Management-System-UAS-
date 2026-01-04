using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Models;
using ProjectMongoDB.Services;
using System.Text.Json;

namespace ProjectMongoDB.Controllers
{
    public class UserController : Controller
    {
        private readonly ProdukService _produkService;
        private readonly OrderService _orderService;
        private readonly LoginService _loginService;
        private readonly IWebHostEnvironment _env;

        public UserController(ProdukService produkService, OrderService orderService, LoginService loginService, IWebHostEnvironment env)
        {
            _produkService = produkService;
            _orderService = orderService;
            _loginService = loginService;
            _env = env;
        }

        // Helper method untuk cek login user
        private bool IsUserLoggedIn()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrEmpty(role) && role == "user";
        }

        private string? GetUsername() => HttpContext.Session.GetString("Username");

        // ==================== DASHBOARD ====================
        public async Task<IActionResult> UserDashboard()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var username = GetUsername();
            ViewBag.Username = username;

            var user = await _loginService.GetByUsernameAsync(username!);
            ViewBag.FullName = user?.FullName ?? username;

            var produkList = await _produkService.GetAsync();
            return View(produkList);
        }

        // ==================== LIHAT PRODUK ====================
        public async Task<IActionResult> LihatProduk()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var produkList = await _produkService.GetAsync();
            return View(produkList);
        }

        // ==================== DETAIL PRODUK ====================
        public async Task<IActionResult> DetailProduk(string id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var produk = await _produkService.GetByIdAsync(id);
            if (produk == null) return NotFound();
            return View(produk);
        }

        // ==================== CART (Session-based) ====================
        public IActionResult Cart()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var cart = GetCartFromSession();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(string productId, int quantity = 1)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var produk = await _produkService.GetByIdAsync(productId);
            if (produk == null) return NotFound();

            var cart = GetCartFromSession();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.Subtotal = existingItem.Price * existingItem.Quantity;
            }
            else
            {
                cart.Add(new OrderItem
                {
                    ProductId = produk.Id,
                    ProductName = produk.NamaProduk,
                    GambarUrl = produk.GambarUrl ?? "",
                    Price = produk.Harga,
                    Quantity = quantity,
                    Subtotal = produk.Harga * quantity
                });
            }

            SaveCartToSession(cart);
            TempData["Success"] = $"{produk.NamaProduk} ditambahkan ke keranjang!";
            return RedirectToAction("LihatProduk");
        }

        [HttpPost]
        public IActionResult UpdateCart(string productId, int quantity)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                    item.Subtotal = item.Price * quantity;
                }
            }

            SaveCartToSession(cart);
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(string productId)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCartToSession(cart);
            return RedirectToAction("Cart");
        }

        public IActionResult ClearCart()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Cart");
        }

        // ==================== CHECKOUT ====================
        public async Task<IActionResult> Checkout()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var cart = GetCartFromSession();
            if (!cart.Any())
            {
                TempData["Error"] = "Keranjang kosong!";
                return RedirectToAction("Cart");
            }

            var username = GetUsername();
            var user = await _loginService.GetByUsernameAsync(username!);

            ViewBag.User = user;
            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(c => c.Subtotal);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string customerName, string customerPhone, string customerAddress, string paymentMethod, string notes)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var cart = GetCartFromSession();
            if (!cart.Any())
            {
                TempData["Error"] = "Keranjang kosong!";
                return RedirectToAction("Cart");
            }

            var username = GetUsername();

            var order = new Order
            {
                CustomerUsername = username!,
                CustomerName = customerName,
                CustomerPhone = customerPhone,
                CustomerAddress = customerAddress,
                Items = cart,
                TotalAmount = cart.Sum(c => c.Subtotal),
                PaymentMethod = paymentMethod,
                Notes = notes ?? ""
            };

            var (success, message) = await _orderService.CreateOrderAsync(order);

            if (success)
            {
                HttpContext.Session.Remove("Cart");
                TempData["Success"] = message;
                return RedirectToAction("OrderSuccess", new { orderId = order.Id });
            }

            TempData["Error"] = message;
            return RedirectToAction("Checkout");
        }

        public async Task<IActionResult> OrderSuccess(string orderId)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            // Get order dari database berdasarkan order number atau yang terbaru
            var username = GetUsername();
            var orders = await _orderService.GetByCustomerAsync(username!);
            var order = orders.FirstOrDefault();

            return View(order);
        }

        // ==================== ORDER HISTORY ====================
        public async Task<IActionResult> OrderHistory()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var username = GetUsername();
            var orders = await _orderService.GetByCustomerAsync(username!);
            return View(orders);
        }

        public async Task<IActionResult> OrderDetail(string id)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();

            // Pastikan order milik user yang login
            var username = GetUsername();
            if (order.CustomerUsername != username)
            {
                return Forbid();
            }

            return View(order);
        }

        // ==================== PROFILE ====================
        public async Task<IActionResult> Profile()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var username = GetUsername();
            var user = await _loginService.GetByUsernameAsync(username!);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(string fullName, string phone, string address, IFormFile? profilePicture)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            var username = GetUsername();

            // Handle profile picture upload
            if (profilePicture != null && profilePicture.Length > 0)
            {
                var fileName = username + "_" + Guid.NewGuid().ToString().Substring(0, 8) + Path.GetExtension(profilePicture.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "assets", "profile");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }

                var pictureUrl = "/assets/profile/" + fileName;
                await _loginService.UpdateProfilePictureAsync(username!, pictureUrl);
                HttpContext.Session.SetString("ProfilePicture", pictureUrl);
            }

            var success = await _loginService.UpdateProfileAsync(username!, fullName, phone, address);

            if (success)
            {
                HttpContext.Session.SetString("FullName", fullName ?? username!);
                TempData["Success"] = "Profile berhasil diupdate!";
            }
            else
            {
                TempData["Error"] = "Gagal mengupdate profile";
            }

            return RedirectToAction("Profile");
        }

        // ==================== CHANGE PASSWORD ====================
        public IActionResult ChangePassword()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Index", "Login");

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Password baru dan konfirmasi tidak sama!";
                return View();
            }

            var username = GetUsername();
            var (success, message) = await _loginService.ChangePasswordAsync(username!, oldPassword, newPassword);

            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction("Profile");
            }

            TempData["Error"] = message;
            return View();
        }

        // ==================== CART HELPER METHODS ====================
        private List<OrderItem> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<OrderItem>();
            }
            return JsonSerializer.Deserialize<List<OrderItem>>(cartJson) ?? new List<OrderItem>();
        }

        private void SaveCartToSession(List<OrderItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }
    }
}
