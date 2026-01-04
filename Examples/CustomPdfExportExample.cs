// FILE CONTOH: Jika ingin custom styling lebih lanjut di PDF

using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using System.Globalization;
using ProjectMongoDB.Models;

namespace ProjectMongoDB.Examples
{
    /// <summary>
    /// CONTOH KODE: Custom PDF dengan styling yang lebih advanced
    /// Tidak perlu digunakan, hanya untuk reference/pembelajaran
    /// </summary>
    public class CustomPdfExportExample
    {
        /// <summary>
        /// Contoh: Export PDF dengan design yang lebih premium
        /// </summary>
        public static void ExportPdfPremium(List<LaporanPenjualan> data, MemoryStream memoryStream)
        {
            var writer = new PdfWriter(memoryStream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            // Set margins
            document.SetMargins(20, 20, 20, 20);

            // ============ HEADER DENGAN DESIGN ============
            var headerTable = new Table(2);
            headerTable.SetWidth(UnitValue.CreatePercentValue(100));
            headerTable.SetBackgroundColor(ColorConstants.LIGHT_GRAY);

            // Kolom kiri: Company info
            headerTable.AddCell(new Cell()
                .SetPadding(10)
                .Add(new Paragraph("PT. PERUSAHAAN ANDA")
                    .SetFontSize(14)
                    .SetBold()
                    .SetFontColor(ColorConstants.DARK_GRAY))
                .Add(new Paragraph("Jl. Alamat Lengkap")
                    .SetFontSize(10))
                .Add(new Paragraph("Telepon: 021-xxxx")
                    .SetFontSize(10)));

            // Kolom kanan: Title
            headerTable.AddCell(new Cell()
                .SetTextAlignment(TextAlignment.RIGHT)
                .SetPadding(10)
                .Add(new Paragraph("LAPORAN PENJUALAN")
                    .SetFontSize(16)
                    .SetBold()
                    .SetFontColor(new DeviceRgb(200, 90, 58)))  // Warna brown
            );

            document.Add(headerTable);
            document.Add(new Paragraph("\n"));

            // ============ INFO PERIODE ============
            var infoTable = new Table(3);
            infoTable.SetWidth(UnitValue.CreatePercentValue(100));

            infoTable.AddCell(new Cell()
                .Add(new Paragraph("Periode: 01/01/2025 - 31/01/2025").SetFontSize(11)));
            infoTable.AddCell(new Cell()
                .SetTextAlignment(TextAlignment.CENTER)
                .Add(new Paragraph("Status: Final").SetFontSize(11)));
            infoTable.AddCell(new Cell()
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph($"Cetak: {DateTime.Now:dd/MM/yyyy HH:mm}").SetFontSize(11)));

            document.Add(infoTable);
            document.Add(new Paragraph("\n"));

            // ============ DATA TABLE ============
            var table = new Table(5);
            table.SetWidth(UnitValue.CreatePercentValue(100));

            // Header style
            var headerColor = new DeviceRgb(139, 69, 19);  // Brown
            var headerCellStyle = new Cell()
                .SetBackgroundColor(headerColor)
                .SetPadding(10);

            table.AddHeaderCell(headerCellStyle.Add(new Paragraph("Tanggal")
                .SetBold()
                .SetFontColor(ColorConstants.WHITE)));
            table.AddHeaderCell(headerCellStyle.Add(new Paragraph("Nama Produk")
                .SetBold()
                .SetFontColor(ColorConstants.WHITE)));
            table.AddHeaderCell(headerCellStyle.Add(new Paragraph("Jumlah")
                .SetBold()
                .SetFontColor(ColorConstants.WHITE)));
            table.AddHeaderCell(headerCellStyle.Add(new Paragraph("Harga Satuan")
                .SetBold()
                .SetFontColor(ColorConstants.WHITE)));
            table.AddHeaderCell(headerCellStyle.Add(new Paragraph("Total")
                .SetBold()
                .SetFontColor(ColorConstants.WHITE)));

            // Data rows dengan alternating colors
            decimal grandTotal = 0;
            int rowNum = 0;

            foreach (var laporan in data)
            {
                var cellColor = rowNum % 2 == 0 ? ColorConstants.WHITE : new DeviceRgb(255, 248, 231);
                var cellStyle = new Cell()
                    .SetBackgroundColor(cellColor)
                    .SetPadding(8);

                table.AddCell(cellStyle.Add(new Paragraph(laporan.Tanggal.ToString("dd/MM/yyyy"))));
                table.AddCell(cellStyle.Add(new Paragraph(laporan.NamaProduk)));
                table.AddCell(cellStyle.Add(new Paragraph(laporan.JumlahTerjual.ToString())));
                table.AddCell(cellStyle.Add(new Paragraph("Rp " + laporan.HargaSatuan.ToString("N0", 
                    CultureInfo.GetCultureInfo("id-ID")))));
                table.AddCell(cellStyle.Add(new Paragraph("Rp " + laporan.Total.ToString("N0", 
                    CultureInfo.GetCultureInfo("id-ID")))));

                grandTotal += laporan.Total;
                rowNum++;
            }

            // Total row
            var totalCell = new Cell(1, 4)
                .SetBackgroundColor(new DeviceRgb(255, 242, 213))
                .SetPadding(10)
                .Add(new Paragraph("GRAND TOTAL")
                    .SetBold()
                    .SetFontSize(12))
                .SetTextAlignment(TextAlignment.RIGHT);
            table.AddCell(totalCell);

            var totalValueCell = new Cell()
                .SetBackgroundColor(new DeviceRgb(255, 242, 213))
                .SetPadding(10)
                .Add(new Paragraph("Rp " + grandTotal.ToString("N0", CultureInfo.GetCultureInfo("id-ID")))
                    .SetBold()
                    .SetFontSize(12));
            table.AddCell(totalValueCell);

            document.Add(table);
            document.Add(new Paragraph("\n"));

            // ============ SUMMARY SECTION ============
            var summaryTable = new Table(3);
            summaryTable.SetWidth(UnitValue.CreatePercentValue(100));
            summaryTable.SetBackgroundColor(new DeviceRgb(245, 245, 245));

            var summaryHeaderStyle = new Cell()
                .SetPadding(10);

            summaryTable.AddCell(summaryHeaderStyle.Add(new Paragraph($"Total Transaksi: {data.Count}")
                .SetBold()));
            summaryTable.AddCell(summaryHeaderStyle.Add(new Paragraph(
                $"Total Nilai: Rp {grandTotal.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))}")
                .SetBold()));
            summaryTable.AddCell(summaryHeaderStyle.Add(new Paragraph(
                $"Rata-rata: Rp {(grandTotal / data.Count).ToString("N0", CultureInfo.GetCultureInfo("id-ID"))}")
                .SetBold()));

            document.Add(summaryTable);
            document.Add(new Paragraph("\n\n"));

            // ============ SIGNATURE SECTION ============
            var signatureTable = new Table(3);
            signatureTable.SetWidth(UnitValue.CreatePercentValue(100));

            var signatureColumns = new[] { "Dibuat Oleh", "Disetujui Oleh", "Diketahui Oleh" };
            foreach (var column in signatureColumns)
            {
                signatureTable.AddCell(new Cell()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetPadding(20)
                    .Add(new Paragraph(column).SetFontSize(10))
                    .Add(new Paragraph("\n\n\n"))
                    .Add(new Paragraph("(_________________)")
                        .SetFontSize(9)
                        .SetTextAlignment(TextAlignment.CENTER)));
            }

            document.Add(signatureTable);

            // ============ FOOTER ============
            document.Add(new Paragraph("\n"));
            document.Add(new Paragraph(
                $"Dokumen ini dicetak otomatis oleh Sistem Management Penjualan pada {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(9)
                .SetFontColor(ColorConstants.GRAY));

            document.Close();
        }

        /// <summary>
        /// Contoh: Export PDF dengan multiple sheets/pages
        /// </summary>
        public static void ExportPdfMultiplePages(List<LaporanPenjualan> data, MemoryStream memoryStream)
        {
            var writer = new PdfWriter(memoryStream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            // Split data setiap 20 rows per page
            int pageSize = 20;
            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);

            for (int pageNum = 0; pageNum < totalPages; pageNum++)
            {
                var pageData = data.Skip(pageNum * pageSize).Take(pageSize).ToList();

                // Add page title
                document.Add(new Paragraph($"LAPORAN PENJUALAN - Page {pageNum + 1}/{totalPages}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16)
                    .SetBold());

                // Add table
                var table = new Table(5);
                table.SetWidth(UnitValue.CreatePercentValue(100));

                // Headers
                table.AddHeaderCell(new Cell().Add(new Paragraph("Tanggal").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Nama Produk").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Jumlah").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Harga Satuan").SetBold()));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

                // Data
                foreach (var item in pageData)
                {
                    table.AddCell(new Cell().Add(new Paragraph(item.Tanggal.ToString("dd/MM/yyyy"))));
                    table.AddCell(new Cell().Add(new Paragraph(item.NamaProduk)));
                    table.AddCell(new Cell().Add(new Paragraph(item.JumlahTerjual.ToString())));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + item.HargaSatuan.ToString("N0", 
                        CultureInfo.GetCultureInfo("id-ID")))));
                    table.AddCell(new Cell().Add(new Paragraph("Rp " + item.Total.ToString("N0", 
                        CultureInfo.GetCultureInfo("id-ID")))));
                }

                document.Add(table);

                // Add page break jika bukan halaman terakhir
                if (pageNum < totalPages - 1)
                {
                    document.Add(new AreaBreak());
                }
            }

            document.Close();
        }
    }
}

/*
CARA MENGGUNAKAN CONTOH INI:

1. Untuk premium styling:
   var memoryStream = new MemoryStream();
   CustomPdfExportExample.ExportPdfPremium(laporanList, memoryStream);
   return File(memoryStream.ToArray(), "application/pdf", "Laporan_Premium.pdf");

2. Untuk multiple pages:
   var memoryStream = new MemoryStream();
   CustomPdfExportExample.ExportPdfMultiplePages(laporanList, memoryStream);
   return File(memoryStream.ToArray(), "application/pdf", "Laporan_MultiPage.pdf");
*/
