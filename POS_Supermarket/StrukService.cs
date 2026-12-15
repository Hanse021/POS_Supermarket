
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace POS_Supermarket
{
    // =============================================
    // 1. MODEL ITEM STRUK
    // =============================================

    public class ReceiptItem
    {
        public string Barcode { get; set; }
        public string ProductName { get; set; }

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal LineSubtotal { get; set; }
    }

    // =============================================
    // 2. MODEL DATA STRUK
    // =============================================

    public class ReceiptData
    {
        public string StoreName { get; set; }
        public string StoreAddress { get; set; }
        public string StorePhone { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public string CashierName { get; set; }

        public List<ReceiptItem> Items { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }

        public decimal GrandTotal { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal ChangeAmount { get; set; }

        public ReceiptData()
        {
            Items = new List<ReceiptItem>();
        }
    }

    // =============================================
    // 3. MODEL BARIS CETAK
    // =============================================

    internal class ReceiptTextLine
    {
        public string Text { get; set; }
        public bool Center { get; set; }
        public bool Bold { get; set; }

        public ReceiptTextLine(
            string text,
            bool center,
            bool bold)
        {
            Text = text;
            Center = center;
            Bold = bold;
        }
    }

    // =============================================
    // 4. SERVICE CETAK STRUK
    // =============================================

    public static class StrukService
    {
        private static readonly CultureInfo culture =
            new CultureInfo("id-ID");

        private const int LINE_WIDTH = 32;

        // =========================================
        // A. MENGAMBIL DATA TRANSAKSI DARI DATABASE
        // =========================================

        public static ReceiptData LoadFromDatabase(
            string invoiceNumber)
        {
            ReceiptData receipt = new ReceiptData();

            // Informasi toko.
            // Ganti dengan identitas toko yang sebenarnya.
            receipt.StoreName = "POS SUPERMARKET";
            receipt.StoreAddress =
                "Alamat toko (silakan disesuaikan)";
            receipt.StorePhone =
                "Telp: -";

            long transactionID;

            using (SqlConnection conn =
                Koneksi.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT TOP (1)
                        t.TransactionID,
                        t.InvoiceNumber,
                        t.TransactionDate,
                        t.Subtotal,
                        t.DiscountPercent,
                        t.DiscountAmount,
                        t.GrandTotal,
                        t.PaidAmount,
                        t.ChangeAmount,
                        u.FullName AS CashierName
                    FROM Transactions t
                    INNER JOIN Users u
                        ON t.UserID = u.UserID
                    WHERE t.InvoiceNumber = @InvoiceNumber";

                using (SqlCommand cmd =
                    new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(
                        "@InvoiceNumber",
                        System.Data.SqlDbType.NVarChar,
                        30
                    ).Value = invoiceNumber;

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "Transaksi tidak ditemukan!"
                            );
                        }

                        transactionID =
                            Convert.ToInt64(
                                reader["TransactionID"]);

                        receipt.InvoiceNumber =
                            reader["InvoiceNumber"].ToString();

                        receipt.TransactionDate =
                            Convert.ToDateTime(
                                reader["TransactionDate"]);

                        receipt.Subtotal =
                            Convert.ToDecimal(
                                reader["Subtotal"]);

                        receipt.DiscountPercent =
                            Convert.ToDecimal(
                                reader["DiscountPercent"]);

                        receipt.DiscountAmount =
                            Convert.ToDecimal(
                                reader["DiscountAmount"]);

                        receipt.GrandTotal =
                            Convert.ToDecimal(
                                reader["GrandTotal"]);

                        receipt.PaidAmount =
                            Convert.ToDecimal(
                                reader["PaidAmount"]);

                        receipt.ChangeAmount =
                            Convert.ToDecimal(
                                reader["ChangeAmount"]);

                        receipt.CashierName =
                            reader["CashierName"].ToString();
                    }
                }

                // Mengambil detail produk transaksi
                string detailQuery = @"
                    SELECT
                        BarcodeSnapshot,
                        ProductNameSnapshot,
                        UnitPrice,
                        Quantity,
                        LineSubtotal
                    FROM TransactionDetails
                    WHERE TransactionID = @TransactionID
                    ORDER BY DetailID ASC";

                using (SqlCommand cmd =
                    new SqlCommand(detailQuery, conn))
                {
                    cmd.Parameters.Add(
                        "@TransactionID",
                        System.Data.SqlDbType.BigInt
                    ).Value = transactionID;

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ReceiptItem item =
                                new ReceiptItem();

                            item.Barcode =
                                reader["BarcodeSnapshot"].ToString();

                            item.ProductName =
                                reader["ProductNameSnapshot"].ToString();

                            item.UnitPrice =
                                Convert.ToDecimal(
                                    reader["UnitPrice"]);

                            item.Quantity =
                                Convert.ToInt32(
                                    reader["Quantity"]);

                            item.LineSubtotal =
                                Convert.ToDecimal(
                                    reader["LineSubtotal"]);

                            receipt.Items.Add(item);
                        }
                    }
                }
            }

            return receipt;
        }

        // =========================================
        // B. MEMBUAT BARIS-BARIS STRUK
        // =========================================

        private static List<ReceiptTextLine> BuildLines(
            ReceiptData data)
        {
            List<ReceiptTextLine> lines =
                new List<ReceiptTextLine>();

            AddLine(lines, data.StoreName, true, true);

            AddWrappedLines(
                lines, data.StoreAddress, true);

            AddWrappedLines(
                lines, data.StorePhone, true);

            AddLine(lines, "", false, false);

            AddLine(
                lines,
                new string('=', LINE_WIDTH),
                false, true
            );

            AddWrappedLines(
                lines, "No: " + data.InvoiceNumber, false);

            AddWrappedLines(
                lines,
                "Tanggal: " +
                data.TransactionDate.ToString(
                    "dd/MM/yyyy HH:mm", culture),
                false
            );

            AddWrappedLines(
                lines, "Kasir: " + data.CashierName, false);

            AddLine(
                lines,
                new string('-', LINE_WIDTH),
                false, false
            );

            // DAFTAR PRODUK
            foreach (ReceiptItem item in data.Items)
            {
                AddWrappedLines(
                    lines, item.ProductName, false);

                AddWrappedLines(
                    lines, "Barcode: " + item.Barcode, false);

                string quantityPrice =
                    item.Quantity + " x " +
                    item.UnitPrice.ToString("N0", culture);

                AddPair(
                    lines,
                    quantityPrice,
                    FormatMoney(item.LineSubtotal),
                    false
                );
            }

            AddLine(
                lines,
                new string('-', LINE_WIDTH),
                false, false
            );

            // RINGKASAN PEMBAYARAN
            AddPair(
                lines,
                "Subtotal",
                FormatMoney(data.Subtotal),
                false
            );

            AddPair(
                lines,
                "Diskon (" +
                data.DiscountPercent.ToString("0.##", culture) +
                "%)",
                FormatMoney(data.DiscountAmount),
                false
            );

            AddPair(
                lines,
                "GRAND TOTAL",
                FormatMoney(data.GrandTotal),
                true
            );

            AddPair(
                lines,
                "Bayar",
                FormatMoney(data.PaidAmount),
                false
            );

            AddPair(
                lines,
                "KEMBALIAN",
                FormatMoney(data.ChangeAmount),
                true
            );

            AddLine(
                lines,
                new string('=', LINE_WIDTH),
                false, false
            );

            AddLine(
                lines, "Terima Kasih!",
                true, true
            );

            AddLine(
                lines,
                "Simpan struk ini sebagai bukti.",
                true, false
            );

            return lines;
        }

        // =========================================
        // C. HELPER BARIS STRUK
        // =========================================

        private static void AddLine(
            List<ReceiptTextLine> lines,
            string text,
            bool center,
            bool bold)
        {
            lines.Add(
                new ReceiptTextLine(
                    text, center, bold
                )
            );
        }

        private static void AddWrappedLines(
            List<ReceiptTextLine> lines,
            string text,
            bool center)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                AddLine(lines, "", center, false);
                return;
            }

            List<string> wrapped =
                WrapText(text, LINE_WIDTH);

            foreach (string line in wrapped)
            {
                AddLine(lines, line, center, false);
            }
        }

        private static void AddPair(
            List<ReceiptTextLine> lines,
            string left,
            string right,
            bool bold)
        {
            string result = AlignColumns(left, right);

            AddLine(lines, result, false, bold);
        }

        private static string AlignColumns(
            string left,
            string right)
        {
            int maxLeft =
                LINE_WIDTH - right.Length - 1;

            if (maxLeft < 1)
                maxLeft = 1;

            if (right.Length >= LINE_WIDTH)
                right = right.Substring(LINE_WIDTH - 1);

            if (left.Length > maxLeft)
                left = left.Substring(0, maxLeft);

            return left.PadRight(
                LINE_WIDTH - right.Length
            ) + right;
        }

        private static List<string> WrapText(
            string text,
            int maxLength)
        {
            List<string> result =
                new List<string>();

            string current = "";

            string[] words = text.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string word in words)
            {
                if (word.Length > maxLength)
                {
                    if (current.Length > 0)
                    {
                        result.Add(current);
                        current = "";
                    }

                    for (int i = 0; i < word.Length; i += maxLength)
                    {
                        result.Add(
                            word.Substring(
                                i,
                                Math.Min(
                                    maxLength,
                                    word.Length - i
                                )
                            )
                        );
                    }

                    continue;
                }

                string candidate =
                    current.Length == 0
                    ? word
                    : current + " " + word;

                if (candidate.Length > maxLength)
                {
                    result.Add(current);
                    current = word;
                }
                else
                {
                    current = candidate;
                }
            }

            if (current.Length > 0)
                result.Add(current);

            return result;
        }

        private static string FormatMoney(decimal amount)
        {
            return "Rp " + amount.ToString("N0", culture);
        }

        // =========================================
        // D. EXPORT STRUK KE PDF
        // =========================================

        public static string SavePdf(ReceiptData data)
        {
            List<ReceiptTextLine> lines =
                BuildLines(data);

            // Folder penyimpanan PDF
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments),
                "POS_Supermarket",
                "Struk"
            );

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName =
                "Struk_" + data.InvoiceNumber + ".pdf";

            string filePath =
                Path.Combine(folder, fileName);

            using (PdfDocument document =
                new PdfDocument())
            {
                document.Info.Title =
                    "Struk " + data.InvoiceNumber;

                PdfPage page = document.AddPage();

                // Ukuran kertas struk 80 mm
                page.Width = XUnit.FromMillimeter(80);

                const double lineHeight = 12.5;

                double pageHeightPoints =
                    20 + (lines.Count * lineHeight);

                page.Height = XUnit.FromMillimeter(
                    pageHeightPoints * 25.4 / 72.0
                );

                using (XGraphics gfx =
                    XGraphics.FromPdfPage(page))
                {
                    XFont regularFont = new XFont(
                        "Courier New",
                        8,
                        XFontStyleEx.Regular
                    );

                    XFont boldFont = new XFont(
                        "Courier New",
                        8,
                        XFontStyleEx.Bold
                    );

                    double y = 10;

                    foreach (ReceiptTextLine line in lines)
                    {
                        XFont font =
                            line.Bold ? boldFont : regularFont;

                        XRect area = new XRect(
                            8,
                            y,
                            page.Width.Point - 16,
                            lineHeight
                        );

                        XStringFormat format =
                            line.Center
                            ? XStringFormats.Center
                            : XStringFormats.TopLeft;

                        gfx.DrawString(
                            line.Text,
                            font,
                            XBrushes.Black,
                            area,
                            format
                        );

                        y += lineHeight;
                    }
                }

                document.Save(filePath);
            }

            return filePath;
        }

        // =========================================
        // E. PRINT PREVIEW
        // =========================================

        public static void ShowPrintPreview(
            ReceiptData data)
        {
            List<ReceiptTextLine> lines =
                BuildLines(data);

            using (PrintDocument document =
                new PrintDocument())
            {
                document.DocumentName =
                    "Struk " + data.InvoiceNumber;

                document.DefaultPageSettings.Margins =
                    new Margins(8, 8, 8, 8);

                // Lebar 80 mm dalam satuan 1/100 inci
                int height = (int)Math.Ceiling(
                    (20 + lines.Count * 12.5) * 100 / 72
                );

                document.DefaultPageSettings.PaperSize =
                    new PaperSize(
                        "Struk 80mm",
                        315,
                        Math.Max(400, height)
                    );

                document.PrintPage +=
                    delegate (
                        object sender,
                        PrintPageEventArgs e)
                    {
                        using (Font regularFont =
                            new Font("Courier New", 8f))
                        using (Font boldFont =
                            new Font("Courier New", 8f, FontStyle.Bold))
                        using (StringFormat format =
                            new StringFormat())
                        {
                            float y = e.MarginBounds.Top;

                            float lineHeight = 16f;

                            foreach (ReceiptTextLine line in lines)
                            {
                                Font font =
                                    line.Bold ? boldFont : regularFont;

                                format.Alignment =
                                    line.Center
                                    ? StringAlignment.Center
                                    : StringAlignment.Near;

                                format.LineAlignment =
                                    StringAlignment.Center;

                                RectangleF area =
                                    new RectangleF(
                                        e.MarginBounds.Left,
                                        y,
                                        e.MarginBounds.Width,
                                        lineHeight
                                    );

                                e.Graphics.DrawString(
                                    line.Text,
                                    font,
                                    Brushes.Black,
                                    area,
                                    format
                                );

                                y += lineHeight;
                            }
                        }

                        e.HasMorePages = false;
                    };

                using (PrintPreviewDialog preview =
                    new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.Width = 1000;
                    preview.Height = 750;
                    preview.StartPosition =
                        FormStartPosition.CenterScreen;

                    preview.ShowDialog();
                }
            }
        }
    }
}
