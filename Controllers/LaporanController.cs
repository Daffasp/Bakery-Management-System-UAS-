using Microsoft.AspNetCore.Mvc;
using ProjectMongoDB.Models;
using ProjectMongoDB.Services;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.Globalization;

namespace ProjectMongoDB.Controllers
{
    public class LaporanController : Controller
    {
        private readonly LaporanService _laporanService;

        public LaporanController(LaporanService laporanService)
        {
            _laporanService = laporanService;
        }

        // Helper untuk cek admin
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrEmpty(role) && role == "admin";
        }

        // List
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var data = await _laporanService.GetAsync();
            return View(data);
        }

        // Create (GET)
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            return View(new LaporanPenjualan { Tanggal = DateTime.Today });
        }

        // Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LaporanPenjualan model)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            if (!ModelState.IsValid) return View(model);
            await _laporanService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // Edit (GET)
        public async Task<IActionResult> Edit(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var data = await _laporanService.GetByIdAsync(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, LaporanPenjualan model)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            await _laporanService.UpdateAsync(id, model);
            return RedirectToAction(nameof(Index));
        }

        // Delete (GET)
        public async Task<IActionResult> Delete(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var data = await _laporanService.GetByIdAsync(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            await _laporanService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Details (opsional)
        public async Task<IActionResult> Details(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");
            var data = await _laporanService.GetByIdAsync(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // Export to PDF
        public async Task<IActionResult> ExportPdf()
        {
            try
            {
                // Debug: Check if admin
                var role = HttpContext.Session.GetString("Role");
                if (string.IsNullOrEmpty(role) || role != "admin")
                {
                    return Unauthorized(new { message = "Hanya admin yang dapat mengakses fitur ini" });
                }

                // Get data
                var laporanList = await _laporanService.GetAsync();
                if (laporanList == null || laporanList.Count == 0)
                {
                    return BadRequest(new { message = "Tidak ada data laporan untuk diekspor" });
                }

                var memoryStream = new MemoryStream();
                var writer = new PdfWriter(memoryStream);
                writer.SetCloseStream(false); // Jangan tutup stream saat document ditutup
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                // Judul
                var title = new Paragraph("LAPORAN PENJUALAN")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(20)
                    .SetBold();
                document.Add(title);

                // Tanggal cetak
                var printDate = new Paragraph($"Tanggal Cetak: {DateTime.Now:dd MMMM yyyy HH:mm:ss}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(11)
                    .SetMarginBottom(20);
                document.Add(printDate);

                // Tabel
                var table = new Table(5);
                table.SetWidth(UnitValue.CreatePercentValue(100));

                // Header tabel
                table.AddHeaderCell(new Cell().Add(new Paragraph("Tanggal").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Nama Produk").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Jumlah").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Harga Satuan").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

                // Data rows
                decimal grandTotal = 0;
                foreach (var laporan in laporanList)
                {
                    table.AddCell(new Cell().Add(new Paragraph(laporan.Tanggal.ToString("dd/MM/yyyy"))));
                    table.AddCell(new Cell().Add(new Paragraph(laporan.NamaProduk)));
                    table.AddCell(new Cell().Add(new Paragraph(laporan.JumlahTerjual.ToString())));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + laporan.HargaSatuan.ToString("N0", CultureInfo.GetCultureInfo("id-ID")))));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + laporan.Total.ToString("N0", CultureInfo.GetCultureInfo("id-ID")))));
                    grandTotal += laporan.Total;
                }

                // Total row
                var totalCell = new Cell(1, 4)
                    .Add(new Paragraph("GRAND TOTAL").SetBold())
                    .SetTextAlignment(TextAlignment.RIGHT);
                table.AddCell(totalCell);
                table.AddCell(new Cell().Add(new Paragraph("Rp " + grandTotal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))).SetBold()));

                document.Add(table);

                // Footer
                var footer = new Paragraph("\n\nDicetakan oleh sistem management penjualan")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(10)
                    .SetMarginTop(30);
                document.Add(footer);

                document.Close();

                memoryStream.Position = 0;
                var bytes = memoryStream.ToArray();
                var fileName = $"Laporan_Penjualan_{DateTime.Now:ddMMyyyyHHmmss}.pdf";

                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error: {ex.Message}", detail = ex.InnerException?.Message });
            }
        }

        // Export to PDF with optional date filter
        [HttpPost]
        public async Task<IActionResult> ExportPdfWithFilter(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Login");

            var allLaporan = await _laporanService.GetAsync();

            // Apply filters if provided
            if (startDate.HasValue)
                allLaporan = allLaporan.Where(x => x.Tanggal >= startDate.Value).ToList();
            if (endDate.HasValue)
                allLaporan = allLaporan.Where(x => x.Tanggal <= endDate.Value.AddDays(1)).ToList();

            if (!allLaporan.Any())
            {
                return BadRequest("Tidak ada data laporan untuk periode yang dipilih.");
            }

            try
            {
                var memoryStream = new MemoryStream();
                var writer = new PdfWriter(memoryStream);
                writer.SetCloseStream(false); // Jangan tutup stream saat document ditutup
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                // Judul
                var title = new Paragraph("LAPORAN PENJUALAN")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(20)
                    .SetBold();
                document.Add(title);

                // Date range info
                if (startDate.HasValue || endDate.HasValue)
                {
                    var dateInfo = new Paragraph(
                        $"Periode: {(startDate?.ToString("dd/MM/yyyy") ?? "Awal")} s/d {(endDate?.ToString("dd/MM/yyyy") ?? "Akhir")}")
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetFontSize(12)
                        .SetMarginBottom(5);
                    document.Add(dateInfo);
                }

                // Tanggal cetak
                var printDate = new Paragraph($"Tanggal Cetak: {DateTime.Now:dd MMMM yyyy HH:mm:ss}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(11)
                    .SetMarginBottom(20);
                document.Add(printDate);

                // Tabel
                var table = new Table(5);
                table.SetWidth(UnitValue.CreatePercentValue(100));

                // Header tabel
                table.AddHeaderCell(new Cell().Add(new Paragraph("Tanggal").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Nama Produk").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Jumlah").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Harga Satuan").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

                // Data rows
                decimal grandTotal = 0;
                foreach (var laporan in allLaporan)
                {
                    table.AddCell(new Cell().Add(new Paragraph(laporan.Tanggal.ToString("dd/MM/yyyy"))));
                    table.AddCell(new Cell().Add(new Paragraph(laporan.NamaProduk)));
                    table.AddCell(new Cell().Add(new Paragraph(laporan.JumlahTerjual.ToString())));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + laporan.HargaSatuan.ToString("N0", CultureInfo.GetCultureInfo("id-ID")))));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + laporan.Total.ToString("N0", CultureInfo.GetCultureInfo("id-ID")))));
                    grandTotal += laporan.Total;
                }

                // Total row
                var totalCell = new Cell(1, 4)
                    .Add(new Paragraph("GRAND TOTAL").SetBold())
                    .SetTextAlignment(TextAlignment.RIGHT);
                table.AddCell(totalCell);
                table.AddCell(new Cell().Add(new Paragraph("Rp " + grandTotal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))).SetBold()));

                document.Add(table);

                // Summary
                var summary = new Paragraph($"\n\nTotal Transaksi: {allLaporan.Count} | Total Nilai: Rp {grandTotal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(11)
                    .SetBold();
                document.Add(summary);

                // Footer
                var footer = new Paragraph("\n\nDicetakan oleh sistem management penjualan")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(10)
                    .SetMarginTop(30);
                document.Add(footer);

                document.Close();

                memoryStream.Position = 0;
                var bytes = memoryStream.ToArray();
                var fileNameSuffix = "";
                if (startDate.HasValue && endDate.HasValue)
                    fileNameSuffix = $"_{startDate:ddMMyyyy}_sd_{endDate:ddMMyyyy}";

                var fileName = $"Laporan_Penjualan{fileNameSuffix}_{DateTime.Now:HHmmss}.pdf";

                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error generating PDF: {ex.Message}");
            }
        }
    }
}
