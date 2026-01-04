using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Models;
using ProjectMongoDB.Services;

namespace ProjectMongoDB.Controllers
{
    public class ProdukController : Controller
    {
        private readonly ProdukService _produkService;
        private readonly IWebHostEnvironment _env;

        public ProdukController(ProdukService produkService, IWebHostEnvironment env)
        {
            _produkService = produkService;
            _env = env;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrEmpty(role) && role == "admin";
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var produkList = await _produkService.GetAsync();
            return View(produkList);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produk produk, IFormFile? gambar)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            // Handle image upload
            if (gambar != null && gambar.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(gambar.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "assets", "produk");
                
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await gambar.CopyToAsync(stream);
                }
                produk.GambarUrl = "/assets/produk/" + fileName;
            }

            await _produkService.CreateAsync(produk);
            TempData["Success"] = "Produk berhasil ditambahkan!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var produk = await _produkService.GetByIdAsync(id);
            if (produk == null) return NotFound();
            return View(produk);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Produk produk, IFormFile? gambar)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            if (id != produk.Id) return BadRequest();

            // Get existing product to preserve image if no new upload
            var existingProduk = await _produkService.GetByIdAsync(id);

            // Handle image upload
            if (gambar != null && gambar.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(gambar.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "assets", "produk");
                
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await gambar.CopyToAsync(stream);
                }
                produk.GambarUrl = "/assets/produk/" + fileName;

                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingProduk?.GambarUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, existingProduk.GambarUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
            }
            else
            {
                // Preserve existing image
                produk.GambarUrl = existingProduk?.GambarUrl ?? "";
            }

            await _produkService.UpdateAsync(id, produk);
            TempData["Success"] = "Produk berhasil diupdate!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var produk = await _produkService.GetByIdAsync(id);
            if (produk == null) return NotFound();
            return View(produk);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            // Delete image file
            var produk = await _produkService.GetByIdAsync(id);
            if (!string.IsNullOrEmpty(produk?.GambarUrl))
            {
                var imagePath = Path.Combine(_env.WebRootPath, produk.GambarUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }

            await _produkService.DeleteAsync(id);
            TempData["Success"] = "Produk berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var produk = await _produkService.GetByIdAsync(id);
            if (produk == null) return NotFound();
            return View(produk);
        }
    }
}
