
using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace POS_Supermarket
{
    public partial class FrmTransaksi : Form
    {
        // =========================================
        // 1. DEKLARASI KOMPONEN
        // =========================================

        private TextBox txtBarcode;
        private TextBox txtBayar;

        private NumericUpDown nudJumlah;

        private DataGridView dgvKeranjang;

        private Button btnTambah;
        private Button btnHapus;
        private Button btnKosongkan;
        private Button btnCheckout;

        private Label lblSubtotalValue;
        private Label lblDiskonRateValue;
        private Label lblDiskonAmountValue;
        private Label lblGrandTotalValue;
        private Label lblKembalianValue;
        private Label lblStatusPembayaran;

        private decimal currentSubtotal = 0;
        private decimal currentGrandTotal = 0;

        private CultureInfo culture =
            new CultureInfo("id-ID");

        // Data sementara untuk proses checkout
        private class CheckoutItem
        {
            public int ProductID { get; set; }
            public string Barcode { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal LineSubtotal { get; set; }
        }

        // =========================================
        // 2. CONSTRUCTOR
        // =========================================

        public FrmTransaksi()
        {
            InitializeComponent();

            this.Text = "POS Supermarket - Transaksi Kasir";
            this.Size = new Size(1200, 760);
            this.MinimumSize = new Size(1000, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            BuildUI();

            LoadBarcodeSuggestions();

            btnTambah.Click += btnTambah_Click;
            btnHapus.Click += btnHapus_Click;
            btnKosongkan.Click += btnKosongkan_Click;
            btnCheckout.Click += btnCheckout_Click;

            txtBarcode.KeyDown += txtBarcode_KeyDown;
            txtBayar.TextChanged += txtBayar_TextChanged;
        }

        // =========================================
        // 3. MEMBUAT TAMPILAN FORM
        // =========================================

        private void BuildUI()

        {


            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 4;

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 75));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 185));

            // HEADER
            Panel header = new Panel();

            header.Dock = DockStyle.Fill;
            header.BackColor =
                Color.FromArgb(35, 48, 65);

            Label lblTitle = new Label();

            lblTitle.Text = "POS SUPERMARKET";
            lblTitle.Font =
                new Font("Segoe UI", 19, FontStyle.Bold);

            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 10);
            lblTitle.AutoSize = true;

            Label lblSubtitle = new Label();

            lblSubtitle.Text = "Form Transaksi Penjualan";
            lblSubtitle.Font =
                new Font("Segoe UI", 9);

            lblSubtitle.ForeColor = Color.WhiteSmoke;
            lblSubtitle.Location = new Point(25, 43);
            lblSubtitle.AutoSize = true;

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);


            // TOMBOL KEMBALI KE MENU UTAMA
            Button btnMenu = new Button();

            btnMenu.Text = "MENU UTAMA";
            btnMenu.Size = new Size(145, 35);

            btnMenu.BackColor = Color.FromArgb(52, 73, 94);
            btnMenu.ForeColor = Color.White;

            btnMenu.FlatStyle = FlatStyle.Flat;

            btnMenu.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            btnMenu.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnMenu.Location = new Point(
                header.ClientSize.Width - 165, 20
            );

            header.SizeChanged += (sender, e) =>
            {
                btnMenu.Location = new Point(
                    header.ClientSize.Width - 165, 20
                );
            };

            btnMenu.Click += (sender, e) =>
            {
                this.Close();
            };

            header.Controls.Add(btnMenu);


            // PANEL INPUT
            Panel panelInput = new Panel();

            panelInput.Dock = DockStyle.Fill;
            panelInput.BackColor = Color.White;

            Label lblBarcode = CreateLabel(
                "Barcode Produk", 20, 10, 9,
                FontStyle.Bold);

            txtBarcode = new TextBox();

            txtBarcode.Location = new Point(20, 35);
            txtBarcode.Size = new Size(250, 30);
            txtBarcode.Font =
                new Font("Segoe UI", 11);

            Label lblJumlah = CreateLabel(
                "Jumlah", 290, 10, 9,
                FontStyle.Bold);

            nudJumlah = new NumericUpDown();

            nudJumlah.Location = new Point(290, 35);
            nudJumlah.Size = new Size(90, 30);
            nudJumlah.Minimum = 1;
            nudJumlah.Maximum = 9999;
            nudJumlah.Value = 1;

            btnTambah = CreateButton(
                "TAMBAH PRODUK", 410, 32, 145,
                Color.FromArgb(39, 174, 96));

            btnHapus = CreateButton(
                "HAPUS ITEM", 570, 32, 120,
                Color.FromArgb(231, 76, 60));

            btnKosongkan = CreateButton(
                "KOSONGKAN", 705, 32, 120,
                Color.FromArgb(127, 140, 141));

            panelInput.Controls.Add(lblBarcode);
            panelInput.Controls.Add(txtBarcode);
            panelInput.Controls.Add(lblJumlah);
            panelInput.Controls.Add(nudJumlah);
            panelInput.Controls.Add(btnTambah);
            panelInput.Controls.Add(btnHapus);
            panelInput.Controls.Add(btnKosongkan);

            // PANEL KERANJANG
            Panel panelKeranjang = new Panel();

            panelKeranjang.Dock = DockStyle.Fill;
            panelKeranjang.Padding = new Padding(15);
            panelKeranjang.BackColor = Color.White;

            dgvKeranjang = new DataGridView();

            dgvKeranjang.Dock = DockStyle.Fill;
            dgvKeranjang.ReadOnly = true;
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.AllowUserToDeleteRows = false;

            dgvKeranjang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvKeranjang.MultiSelect = false;
            dgvKeranjang.RowHeadersVisible = false;

            dgvKeranjang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKeranjang.BackgroundColor = Color.White;
            dgvKeranjang.Font =
                new Font("Segoe UI", 10);

            dgvKeranjang.RowTemplate.Height = 35;
            dgvKeranjang.EnableHeadersVisualStyles = false;

            dgvKeranjang.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 48, 65);

            dgvKeranjang.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvKeranjang.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvKeranjang.ColumnHeadersHeight = 40;

            dgvKeranjang.Columns.Add(
                CreateColumn("ProductID", "ID", false));

            dgvKeranjang.Columns.Add(
                CreateColumn("Barcode", "Barcode", true));

            dgvKeranjang.Columns.Add(
                CreateColumn("ProductName", "Nama Produk", true));

            dgvKeranjang.Columns.Add(
                CreateColumn("UnitPrice", "Harga Satuan", true));

            dgvKeranjang.Columns.Add(
                CreateColumn("Quantity", "Jumlah", true));

            dgvKeranjang.Columns.Add(
                CreateColumn("LineSubtotal", "Subtotal", true));

            dgvKeranjang.Columns.Add(
                CreateColumn("Stock", "Stok Tersedia", false));

            dgvKeranjang.Columns["UnitPrice"]
                .DefaultCellStyle.Format = "N0";

            dgvKeranjang.Columns["LineSubtotal"]
                .DefaultCellStyle.Format = "N0";

            dgvKeranjang.Columns["UnitPrice"]
                .DefaultCellStyle.FormatProvider = culture;

            dgvKeranjang.Columns["LineSubtotal"]
                .DefaultCellStyle.FormatProvider = culture;

            dgvKeranjang.Columns["UnitPrice"].FillWeight = 110;
            dgvKeranjang.Columns["Quantity"].FillWeight = 70;
            dgvKeranjang.Columns["Barcode"].FillWeight = 120;
            dgvKeranjang.Columns["ProductName"].FillWeight = 160;
            dgvKeranjang.Columns["LineSubtotal"].FillWeight = 120;

            panelKeranjang.Controls.Add(dgvKeranjang);

            // PANEL RINGKASAN
            Panel panelTotal = new Panel();

            panelTotal.Dock = DockStyle.Fill;
            panelTotal.BackColor =
                Color.FromArgb(235, 240, 245);

            panelTotal.Padding = new Padding(8);

            TableLayoutPanel summaryLayout =
                new TableLayoutPanel();

            summaryLayout.Dock = DockStyle.Fill;
            summaryLayout.ColumnCount = 2;
            summaryLayout.RowCount = 1;

            summaryLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 55));

            summaryLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 45));

            // BAGIAN KIRI: RINCIAN HARGA
            Panel panelSummary = new Panel();

            panelSummary.Dock = DockStyle.Fill;

            Label lblSubtotal = CreateLabel(
                "Subtotal Belanja", 15, 12,
                11, FontStyle.Bold);

            lblSubtotalValue = CreateLabel(
                "Rp 0", 170, 12,
                11, FontStyle.Regular);

            Label lblDiskon = CreateLabel(
                "Diskon (%)", 15, 43,
                10, FontStyle.Regular);

            lblDiskonRateValue = CreateLabel(
                "0%", 170, 43,
                10, FontStyle.Regular);

            Label lblPotongan = CreateLabel(
                "Nominal Potongan", 280, 43,
                10, FontStyle.Regular);

            lblDiskonAmountValue = CreateLabel(
                "Rp 0", 415, 43,
                10, FontStyle.Regular);

            Label lblGrandTotal = CreateLabel(
                "GRAND TOTAL", 15, 88,
                12, FontStyle.Bold);

            lblGrandTotalValue = CreateLabel(
                "Rp 0", 170, 83,
                18, FontStyle.Bold);

            lblGrandTotalValue.ForeColor =
                Color.FromArgb(39, 174, 96);

            panelSummary.Controls.Add(lblSubtotal);
            panelSummary.Controls.Add(lblSubtotalValue);
            panelSummary.Controls.Add(lblDiskon);
            panelSummary.Controls.Add(lblDiskonRateValue);
            panelSummary.Controls.Add(lblPotongan);
            panelSummary.Controls.Add(lblDiskonAmountValue);
            panelSummary.Controls.Add(lblGrandTotal);
            panelSummary.Controls.Add(lblGrandTotalValue);

            // BAGIAN KANAN: PEMBAYARAN
            Panel panelPayment = new Panel();

            panelPayment.Dock = DockStyle.Fill;

            Label lblBayar = CreateLabel(
                "UANG BAYAR (Rp)", 12, 10,
                10, FontStyle.Bold);

            txtBayar = new TextBox();

            txtBayar.Location = new Point(145, 7);
            txtBayar.Size = new Size(190, 30);
            txtBayar.Font =
                new Font("Segoe UI", 11);

            Label lblKembalian = CreateLabel(
                "KEMBALIAN", 12, 52,
                10, FontStyle.Bold);

            lblKembalianValue = CreateLabel(
                "Rp 0", 145, 49,
                14, FontStyle.Bold);

            Label lblStatus = CreateLabel(
                "STATUS", 12, 88,
                9, FontStyle.Bold);

            lblStatusPembayaran = CreateLabel(
                "Masukkan nominal pembayaran.",
                75, 87, 9, FontStyle.Regular);

            lblStatusPembayaran.AutoSize = false;
            lblStatusPembayaran.Size =
                new Size(380, 35);

            lblStatusPembayaran.ForeColor = Color.DimGray;

            btnCheckout = CreateButton(
    "BAYAR & CETAK", 145, 126, 190,
    Color.FromArgb(39, 174, 96));

            panelPayment.Controls.Add(lblBayar);
            panelPayment.Controls.Add(txtBayar);
            panelPayment.Controls.Add(lblKembalian);
            panelPayment.Controls.Add(lblKembalianValue);
            panelPayment.Controls.Add(lblStatus);
            panelPayment.Controls.Add(lblStatusPembayaran);
            panelPayment.Controls.Add(btnCheckout);

            summaryLayout.Controls.Add(panelSummary, 0, 0);
            summaryLayout.Controls.Add(panelPayment, 1, 0);

            panelTotal.Controls.Add(summaryLayout);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(panelInput, 0, 1);
            layout.Controls.Add(panelKeranjang, 0, 2);
            layout.Controls.Add(panelTotal, 0, 3);

            this.Controls.Add(layout);
        }

        // =========================================
        // 4. HELPER LABEL
        // =========================================

        private Label CreateLabel(
            string text,
            int x,
            int y,
            float fontSize,
            FontStyle style)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Font = new Font(
                "Segoe UI", fontSize, style);

            lbl.AutoSize = true;

            return lbl;
        }

        // =========================================
        // 5. HELPER KOLOM DATAGRIDVIEW
        // =========================================

        private DataGridViewTextBoxColumn CreateColumn(
            string name,
            string header,
            bool visible)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.Name = name;
            column.HeaderText = header;
            column.Visible = visible;
            column.ReadOnly = true;

            column.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            return column;
        }

        // =========================================
        // 6. HELPER TOMBOL
        // =========================================

        private Button CreateButton(
            string text,
            int x,
            int y,
            int width,
            Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 35);

            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;

            btn.Font = new Font(
                "Segoe UI", 8, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;

            return btn;
        }

        // =========================================
        // 7. INPUT BARCODE
        // =========================================

        private void txtBarcode_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddProductToCart();
            }
        }

        // =========================================
        // 8. MENAMBAHKAN PRODUK
        // =========================================

        private void AddProductToCart()
        {
            string barcode = txtBarcode.Text.Trim();
            int jumlah = (int)nudJumlah.Value;

            if (string.IsNullOrWhiteSpace(barcode))
            {
                MessageBox.Show(
                    "Masukkan barcode produk terlebih dahulu!");

                txtBarcode.Focus();
                return;
            }

            try
            {
                int productID;
                string productName;
                decimal price;
                int stock;

                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT ProductID, ProductName, Price, Stock
                        FROM Products
                        WHERE Barcode = @Barcode
                          AND IsActive = 1";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@Barcode",
                            SqlDbType.NVarChar, 50
                        ).Value = barcode;

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Produk tidak ditemukan!");

                                txtBarcode.SelectAll();
                                txtBarcode.Focus();
                                return;
                            }

                            productID = Convert.ToInt32(
                                reader["ProductID"]);

                            productName = reader[
                                "ProductName"].ToString();

                            price = Convert.ToDecimal(
                                reader["Price"]);

                            stock = Convert.ToInt32(
                                reader["Stock"]);
                        }
                    }
                }

                if (stock <= 0)
                {
                    MessageBox.Show("Stok produk habis!");
                    return;
                }

                foreach (DataGridViewRow row in dgvKeranjang.Rows)
                {
                    int existingID = Convert.ToInt32(
                        row.Cells["ProductID"].Value);

                    if (existingID == productID)
                    {
                        int oldQuantity = Convert.ToInt32(
                            row.Cells["Quantity"].Value);

                        int newQuantity = oldQuantity + jumlah;

                        if (newQuantity > stock)
                        {
                            MessageBox.Show(
                                "Jumlah melebihi stok tersedia: " + stock);

                            return;
                        }

                        row.Cells["Quantity"].Value = newQuantity;

                        row.Cells["LineSubtotal"].Value =
                            price * newQuantity;

                        RecalculateSummary();
                        ClearBarcodeInput();
                        return;
                    }
                }

                if (jumlah > stock)
                {
                    MessageBox.Show(
                        "Jumlah melebihi stok tersedia: " + stock);

                    return;
                }

                dgvKeranjang.Rows.Add(
                    productID,
                    barcode,
                    productName,
                    price,
                    jumlah,
                    price * jumlah,
                    stock
                );

                RecalculateSummary();
                ClearBarcodeInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menambahkan produk:\n" + ex.Message);
            }
        }

        private void btnTambah_Click(
            object sender, EventArgs e)
        {
            AddProductToCart();
        }

        // =========================================
        // 9. PERHITUNGAN DISKON
        // =========================================

        private void RecalculateSummary()
        {
            currentSubtotal = 0;

            foreach (DataGridViewRow row in dgvKeranjang.Rows)
            {
                currentSubtotal += Convert.ToDecimal(
                    row.Cells["LineSubtotal"].Value);
            }

            HasilDiskon hasil =
                KalkulasiDiskon.Hitung(currentSubtotal);

            currentGrandTotal = hasil.GrandTotal;

            lblSubtotalValue.Text =
                hasil.Subtotal.ToString("C0", culture);

            lblDiskonRateValue.Text =
                hasil.PersentaseDiskon.ToString("0.##") + "%";

            lblDiskonAmountValue.Text =
                hasil.NominalDiskon.ToString("C0", culture);

            lblGrandTotalValue.Text =
                hasil.GrandTotal.ToString("C0", culture);

            UpdatePaymentStatus();
        }

        // =========================================
        // 10. PEMBAYARAN
        // =========================================

        private void txtBayar_TextChanged(
            object sender, EventArgs e)
        {
            UpdatePaymentStatus();
        }

        private void UpdatePaymentStatus()
        {
            lblKembalianValue.Text = "Rp 0";
            lblKembalianValue.ForeColor = Color.Black;

            if (dgvKeranjang.Rows.Count == 0)
            {
                lblStatusPembayaran.Text =
                    "Tambahkan produk terlebih dahulu.";

                lblStatusPembayaran.ForeColor = Color.DimGray;
                return;
            }

            decimal paidAmount;

            if (!decimal.TryParse(
                txtBayar.Text.Trim(),
                NumberStyles.Number,
                culture,
                out paidAmount) || paidAmount < 0)
            {
                lblStatusPembayaran.Text =
                    "Nominal pembayaran tidak valid.";

                lblStatusPembayaran.ForeColor = Color.Red;
                return;
            }

            if (paidAmount < currentGrandTotal)
            {
                lblKembalianValue.Text = "Belum cukup";
                lblKembalianValue.ForeColor = Color.Red;

                lblStatusPembayaran.Text =
                    "Pembayaran kurang " +
                    (currentGrandTotal - paidAmount)
                    .ToString("C0", culture);

                lblStatusPembayaran.ForeColor = Color.Red;
                return;
            }

            decimal change = paidAmount - currentGrandTotal;

            lblKembalianValue.Text =
                change.ToString("C0", culture);

            lblKembalianValue.ForeColor =
                Color.FromArgb(39, 174, 96);

            lblStatusPembayaran.Text =
                "Pembayaran mencukupi.";

            lblStatusPembayaran.ForeColor =
                Color.FromArgb(39, 174, 96);
        }

        // =========================================
        // 11. HAPUS ITEM
        // =========================================

        private void btnHapus_Click(
            object sender, EventArgs e)
        {
            if (dgvKeranjang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih produk terlebih dahulu!");
                return;
            }

            int index = dgvKeranjang.SelectedRows[0].Index;

            dgvKeranjang.Rows.RemoveAt(index);

            RecalculateSummary();
        }

        // =========================================
        // 12. KOSONGKAN KERANJANG
        // =========================================

        private void btnKosongkan_Click(
            object sender, EventArgs e)
        {
            if (dgvKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Yakin ingin mengosongkan seluruh keranjang?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                dgvKeranjang.Rows.Clear();
                txtBayar.Clear();
                RecalculateSummary();
            }
        }

        // =========================================
        // 13. CHECKOUT
        // =========================================

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            // 1. Validasi keranjang
            if (dgvKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!");
                return;
            }

            // 2. Validasi pembayaran
            decimal paidAmount;
            if (!decimal.TryParse(
                txtBayar.Text.Trim(),
                NumberStyles.Number,
                culture,
                out paidAmount) || paidAmount < 0)
            {
                MessageBox.Show("Masukkan nominal pembayaran yang valid!");
                txtBayar.Focus();
                return;
            }

            if (paidAmount < currentGrandTotal)
            {
                MessageBox.Show("Pembayaran belum mencukupi!");
                txtBayar.Focus();
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Apakah Anda yakin ingin menyelesaikan transaksi?",
                "Konfirmasi Checkout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                string invoiceNumber =
                    "INV-" +
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") + "-" +
                    Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();

                decimal finalSubtotal = 0m;
                decimal finalDiscount = 0m;
                decimal finalGrandTotal = 0m;
                decimal finalChange = 0m;

                // Variabel diletakkan di luar blok using agar bisa dipakai
                // setelah transaksi SQL selesai.
                ReceiptData receiptData = null;
                string pdfPath = null;

                // =========================================
                // A. SIMPAN TRANSAKSI KE DATABASE
                // =========================================
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction sqlTransaction =
                        conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            // Cari user kasir yang aktif
                            int userID;

                            string userQuery = @"
                                SELECT TOP 1 UserID
                                FROM Users WITH (UPDLOCK, HOLDLOCK)
                                WHERE Username = @Username
                                  AND IsActive = 1";

                            using (SqlCommand cmd = new SqlCommand(
                                userQuery, conn, sqlTransaction))
                            {
                                cmd.Parameters.Add(
                                    "@Username", SqlDbType.NVarChar, 50
                                ).Value = "kasir";

                                object userResult = cmd.ExecuteScalar();

                                if (userResult == null || userResult == DBNull.Value)
                                {
                                    throw new Exception(
                                        "Akun kasir 'kasir' tidak ditemukan atau tidak aktif."
                                    );
                                }

                                userID = Convert.ToInt32(userResult);
                            }

                            // Validasi ulang produk, harga, dan stok dari database
                            List<CheckoutItem> items = new List<CheckoutItem>();
                            finalSubtotal = 0m;

                            foreach (DataGridViewRow row in dgvKeranjang.Rows)
                            {
                                int productID = Convert.ToInt32(
                                    row.Cells["ProductID"].Value);

                                int quantity = Convert.ToInt32(
                                    row.Cells["Quantity"].Value);

                                decimal cartPrice = Convert.ToDecimal(
                                    row.Cells["UnitPrice"].Value);

                                string productName;
                                string barcode;
                                decimal databasePrice;
                                int currentStock;

                                string productQuery = @"
                                    SELECT Barcode, ProductName, Price, Stock
                                    FROM Products WITH (UPDLOCK, HOLDLOCK)
                                    WHERE ProductID = @ProductID
                                      AND IsActive = 1";

                                using (SqlCommand cmd = new SqlCommand(
                                    productQuery, conn, sqlTransaction))
                                {
                                    cmd.Parameters.Add(
                                        "@ProductID", SqlDbType.Int
                                    ).Value = productID;

                                    using (SqlDataReader reader = cmd.ExecuteReader())
                                    {
                                        if (!reader.Read())
                                        {
                                            throw new Exception(
                                                "Produk dengan ID " + productID +
                                                " tidak ditemukan atau sudah tidak aktif."
                                            );
                                        }

                                        barcode = reader["Barcode"].ToString();
                                        productName = reader["ProductName"].ToString();
                                        databasePrice = Convert.ToDecimal(reader["Price"]);
                                        currentStock = Convert.ToInt32(reader["Stock"]);
                                    }
                                }

                                if (currentStock < quantity)
                                {
                                    throw new Exception(
                                        "Stok " + productName + " tidak mencukupi.\n" +
                                        "Stok tersedia: " + currentStock +
                                        "\nJumlah dibeli: " + quantity
                                    );
                                }

                                if (databasePrice != cartPrice)
                                {
                                    throw new Exception(
                                        "Harga produk " + productName +
                                        " telah berubah. Hapus produk dari keranjang " +
                                        "dan tambahkan kembali."
                                    );
                                }

                                decimal lineSubtotal = databasePrice * quantity;

                                items.Add(new CheckoutItem
                                {
                                    ProductID = productID,
                                    Barcode = barcode,
                                    ProductName = productName,
                                    UnitPrice = databasePrice,
                                    Quantity = quantity,
                                    LineSubtotal = lineSubtotal
                                });

                                finalSubtotal += lineSubtotal;
                            }

                            // Hitung ulang diskon dari nilai database terbaru
                            HasilDiskon diskon =
                                KalkulasiDiskon.Hitung(finalSubtotal);

                            finalDiscount = diskon.NominalDiskon;
                            finalGrandTotal = diskon.GrandTotal;

                            if (paidAmount < finalGrandTotal)
                            {
                                throw new Exception(
                                    "Pembayaran tidak mencukupi setelah validasi ulang.\n" +
                                    "Total yang harus dibayar: " +
                                    finalGrandTotal.ToString("C0", culture)
                                );
                            }

                            finalChange = paidAmount - finalGrandTotal;

                            // Simpan header transaksi
                            string transactionQuery = @"
                                INSERT INTO Transactions
                                (
                                    InvoiceNumber, UserID, Subtotal,
                                    DiscountPercent, DiscountAmount,
                                    GrandTotal, PaidAmount, ChangeAmount
                                )
                                OUTPUT INSERTED.TransactionID
                                VALUES
                                (
                                    @InvoiceNumber, @UserID, @Subtotal,
                                    @DiscountPercent, @DiscountAmount,
                                    @GrandTotal, @PaidAmount, @ChangeAmount
                                )";

                            long transactionID;

                            using (SqlCommand cmd = new SqlCommand(
                                transactionQuery, conn, sqlTransaction))
                            {
                                cmd.Parameters.Add(
                                    "@InvoiceNumber", SqlDbType.NVarChar, 30
                                ).Value = invoiceNumber;

                                cmd.Parameters.Add(
                                    "@UserID", SqlDbType.Int
                                ).Value = userID;

                                AddDecimalParameter(cmd, "@Subtotal", 18, 2, finalSubtotal);
                                AddDecimalParameter(cmd, "@DiscountPercent", 5, 2, diskon.PersentaseDiskon);
                                AddDecimalParameter(cmd, "@DiscountAmount", 18, 2, finalDiscount);
                                AddDecimalParameter(cmd, "@GrandTotal", 18, 2, finalGrandTotal);
                                AddDecimalParameter(cmd, "@PaidAmount", 18, 2, paidAmount);
                                AddDecimalParameter(cmd, "@ChangeAmount", 18, 2, finalChange);

                                transactionID = Convert.ToInt64(cmd.ExecuteScalar());
                            }

                            // Simpan detail setiap produk
                            string detailQuery = @"
                                INSERT INTO TransactionDetails
                                (
                                    TransactionID, ProductID,
                                    BarcodeSnapshot, ProductNameSnapshot,
                                    UnitPrice, Quantity, LineSubtotal
                                )
                                VALUES
                                (
                                    @TransactionID, @ProductID,
                                    @Barcode, @ProductName,
                                    @UnitPrice, @Quantity, @LineSubtotal
                                )";

                            foreach (CheckoutItem item in items)
                            {
                                using (SqlCommand cmd = new SqlCommand(
                                    detailQuery, conn, sqlTransaction))
                                {
                                    cmd.Parameters.Add(
                                        "@TransactionID", SqlDbType.BigInt
                                    ).Value = transactionID;

                                    cmd.Parameters.Add(
                                        "@ProductID", SqlDbType.Int
                                    ).Value = item.ProductID;

                                    cmd.Parameters.Add(
                                        "@Barcode", SqlDbType.NVarChar, 50
                                    ).Value = item.Barcode;

                                    cmd.Parameters.Add(
                                        "@ProductName", SqlDbType.NVarChar, 150
                                    ).Value = item.ProductName;

                                    AddDecimalParameter(cmd, "@UnitPrice", 18, 2, item.UnitPrice);

                                    cmd.Parameters.Add(
                                        "@Quantity", SqlDbType.Int
                                    ).Value = item.Quantity;

                                    AddDecimalParameter(cmd, "@LineSubtotal", 18, 2, item.LineSubtotal);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Kurangi stok produk
                            string stockQuery = @"
                                UPDATE Products
                                SET Stock = Stock - @Quantity,
                                    UpdatedAt = SYSDATETIME()
                                WHERE ProductID = @ProductID
                                  AND IsActive = 1
                                  AND Stock >= @Quantity";

                            foreach (CheckoutItem item in items)
                            {
                                using (SqlCommand cmd = new SqlCommand(
                                    stockQuery, conn, sqlTransaction))
                                {
                                    cmd.Parameters.Add(
                                        "@ProductID", SqlDbType.Int
                                    ).Value = item.ProductID;

                                    cmd.Parameters.Add(
                                        "@Quantity", SqlDbType.Int
                                    ).Value = item.Quantity;

                                    int affectedRows = cmd.ExecuteNonQuery();

                                    if (affectedRows != 1)
                                    {
                                        throw new Exception(
                                            "Gagal memperbarui stok produk: " + item.ProductName
                                        );
                                    }
                                }
                            }

                            // Semua operasi database berhasil
                            sqlTransaction.Commit();
                        }
                        catch
                        {
                            // Jika salah satu operasi database gagal,
                            // batalkan seluruh perubahan dalam transaksi ini.
                            try
                            {
                                sqlTransaction.Rollback();
                            }
                            catch
                            {
                                // Abaikan error rollback agar error asli tetap dilaporkan.
                            }

                            throw;
                        }
                    }
                }

                // =========================================
                // B. BUAT PDF SETELAH DATABASE COMMIT
                // =========================================
                try
                {
                    receiptData = StrukService.LoadFromDatabase(invoiceNumber);
                    pdfPath = StrukService.SavePdf(receiptData);
                }
                catch (Exception receiptError)
                {
                    // Transaksi database sudah berhasil. Kegagalan PDF
                    // tidak boleh dilaporkan sebagai kegagalan checkout.
                    MessageBox.Show(
                        "Transaksi berhasil tersimpan, tetapi PDF gagal dibuat.\n\n" +
                        receiptError.Message,
                        "Peringatan Cetak Struk",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                // =========================================
                // C. TAMPILKAN RINGKASAN TRANSAKSI
                // =========================================
                string successMessage =
                    "TRANSAKSI BERHASIL!\n\n" +
                    "Invoice: " + invoiceNumber + "\n\n" +
                    "Subtotal: " + finalSubtotal.ToString("C0", culture) + "\n" +
                    "Potongan: " + finalDiscount.ToString("C0", culture) + "\n" +
                    "Grand Total: " + finalGrandTotal.ToString("C0", culture) + "\n" +
                    "Uang Bayar: " + paidAmount.ToString("C0", culture) + "\n" +
                    "Kembalian: " + finalChange.ToString("C0", culture);

                if (!string.IsNullOrEmpty(pdfPath))
                {
                    successMessage +=
                        "\n\nStruk PDF berhasil disimpan di:\n" + pdfPath;
                }

                MessageBox.Show(
                    successMessage,
                    "Checkout Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Reset keranjang setelah database berhasil COMMIT
                dgvKeranjang.Rows.Clear();
                txtBarcode.Clear();
                txtBayar.Clear();
                nudJumlah.Value = 1;
                RecalculateSummary();
                txtBarcode.Focus();

                // Tampilkan preview jika data struk berhasil dibaca.
                // PDF boleh gagal dibuat, tetapi preview tetap bisa dicoba.
                if (receiptData != null)
                {
                    try
                    {
                        StrukService.ShowPrintPreview(receiptData);
                    }
                    catch (Exception previewError)
                    {
                        MessageBox.Show(
                            "Transaksi sudah tersimpan, tetapi Print Preview gagal dibuka.\n\n" +
                            previewError.Message,
                            "Peringatan Print Preview",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "CHECKOUT GAGAL!\n\n" + ex.Message +
                    "\n\nPeriksa kembali data transaksi. Jika proses database gagal sebelum COMMIT, " +
                    "perubahan dalam transaksi SQL dibatalkan.",
                    "Checkout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // 14. HELPER PARAMETER DECIMAL
        // =========================================

        private void AddDecimalParameter(
            SqlCommand cmd,
            string name,
            byte precision,
            byte scale,
            decimal value)
        {
            SqlParameter parameter =
                cmd.Parameters.Add(name, SqlDbType.Decimal);

            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }

        // =========================================
        // 15. MEMBERSIHKAN INPUT BARCODE
        // =========================================

        private void ClearBarcodeInput()
        {
            txtBarcode.Clear();
            nudJumlah.Value = 1;
            txtBarcode.Focus();
        }


        private void LoadBarcodeSuggestions()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                SELECT Barcode
                FROM Products
                WHERE IsActive = 1
                ORDER BY Barcode ASC";

                    AutoCompleteStringCollection suggestions =
                        new AutoCompleteStringCollection();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suggestions.Add(
                                reader["Barcode"].ToString()
                            );
                        }
                    }

                    // Mengaktifkan fitur rekomendasi barcode
                    txtBarcode.AutoCompleteMode =
                        AutoCompleteMode.Suggest;

                    txtBarcode.AutoCompleteSource =
                        AutoCompleteSource.CustomSource;

                    txtBarcode.AutoCompleteCustomSource =
                        suggestions;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat saran barcode: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
