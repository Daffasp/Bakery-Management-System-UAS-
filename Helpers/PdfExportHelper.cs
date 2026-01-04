using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Image;
using System.Globalization;

namespace ProjectMongoDB.Helpers
{
    /// <summary>
    /// Helper class untuk generate PDF dengan style custom
    /// Bisa digunakan untuk menambah logo, signature, dll
    /// </summary>
    public class PdfExportHelper
    {
        /// <summary>
        /// Generate header dengan logo dan informasi perusahaan
        /// </summary>
        public static void AddCompanyHeader(Document document, string companyName, string address, string phone)
        {
            var headerTable = new Table(2);
            headerTable.SetWidth(UnitValue.CreatePercentValue(100));

            // Logo section (jika ada)
            var logoCell = new Cell().Add(new Paragraph(companyName)
                .SetFontSize(16)
                .SetBold());
            headerTable.AddCell(logoCell);

            // Company info
            var infoCell = new Cell()
                .SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph($"Alamat: {address}")
                    .SetFontSize(10))
                .Add(new Paragraph($"Telepon: {phone}")
                    .SetFontSize(10));
            headerTable.AddCell(infoCell);

            document.Add(headerTable);
            document.Add(new Paragraph("\n"));
        }

        /// <summary>
        /// Generate report title dengan date range
        /// </summary>
        public static void AddReportTitle(Document document, string title, DateTime? startDate = null, DateTime? endDate = null)
        {
            var titlePara = new Paragraph(title)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18)
                .SetBold();
            document.Add(titlePara);

            if (startDate.HasValue && endDate.HasValue)
            {
                var dateRangePara = new Paragraph(
                    $"Periode: {startDate:dd/MM/yyyy} s/d {endDate:dd/MM/yyyy}")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(12);
                document.Add(dateRangePara);
            }

            document.Add(new Paragraph("\n"));
        }

        /// <summary>
        /// Format currency to Rupiah format
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            return "Rp " + amount.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
        }

        /// <summary>
        /// Generate footer dengan signature line
        /// </summary>
        public static void AddSignatureFooter(Document document)
        {
            document.Add(new Paragraph("\n\n\n"));

            var signatureTable = new Table(3);
            signatureTable.SetWidth(UnitValue.CreatePercentValue(100));

            var signatures = new[] { "Dibuat Oleh", "Disetujui Oleh", "Diketahui Oleh" };
            foreach (var sig in signatures)
            {
                var cell = new Cell()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph(sig).SetFontSize(10))
                    .Add(new Paragraph("\n\n\n\n"))
                    .Add(new Paragraph("(_________________)")
                        .SetFontSize(9));
                signatureTable.AddCell(cell);
            }

            document.Add(signatureTable);
            document.Add(new Paragraph("\nDicetakan: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER));
        }

        /// <summary>
        /// Generate summary statistics
        /// </summary>
        public static void AddSummarySection(Document document, int totalRecords, decimal grandTotal, decimal averageValue)
        {
            var summaryTable = new Table(3);
            summaryTable.SetWidth(UnitValue.CreatePercentValue(100));
            summaryTable.SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY);

            summaryTable.AddCell(new Cell()
                .Add(new Paragraph("Total Transaksi: " + totalRecords).SetBold()));
            summaryTable.AddCell(new Cell()
                .Add(new Paragraph("Total Nilai: " + FormatCurrency(grandTotal)).SetBold()));
            summaryTable.AddCell(new Cell()
                .Add(new Paragraph("Rata-rata: " + FormatCurrency(averageValue)).SetBold()));

            document.Add(new Paragraph("\n"));
            document.Add(summaryTable);
            document.Add(new Paragraph("\n"));
        }
    }
}
