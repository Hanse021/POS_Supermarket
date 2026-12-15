
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace POS_Supermarket
{
    public partial class FrmProduk : Form
    {
        // =========================================
        // 1. DEKLARASI KOMPONEN
        // =========================================

        private TextBox txtBarcode;
        private TextBox txtNama;
        private ComboBox cmbKategori;
        private TextBox txtHarga;
        private TextBox txtStok;

        private DataGridView dgvProduk;

        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnBersihkan;
        private Button btnRefresh;

        // Menyimpan ID produk yang sedang dipilih
        private int selectedProductID = 0;

        // =========================================
        // 2. CONSTRUCTOR
        // =========================================

        public FrmProduk()
        {
            InitializeComponent();

            this.Text = "POS Supermarket - Manajemen Produk";
            this.Size = new Size(1200, 760);
            this.MinimumSize = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            BuildUI();

            // Memuat data dari database
            LoadCategories();
            LoadProducts();

            // Menghubungkan tombol dengan fungsi masing-masing
            btnSimpan.Click += btnSimpan_Click;
            btnUbah.Click += btnUbah_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvProduk.CellClick += dgvProduk_CellClick;
        }

        // =========================================
        // 3. MEMBUAT TAMPILAN FORM
        // =========================================



        


        private void BuildUI()
            
        {
           
            // HEADER
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 75;
            header.BackColor = Color.FromArgb(35, 48, 65);

            Label lblTitle = new Label();
            lblTitle.Text = "POS SUPERMARKET";
            lblTitle.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 16);
            lblTitle.AutoSize = true;

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Manajemen Data Produk";
            lblSubtitle.Font = new Font("Segoe UI", 9);
            lblSubtitle.ForeColor = Color.WhiteSmoke;
            lblSubtitle.Location = new Point(25, 48);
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


            // LAYOUT UTAMA
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(18);
            layout.ColumnCount = 2;
            layout.RowCount = 1;

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 32));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 68));

            // =====================================
            // PANEL INPUT PRODUK
            // =====================================

            Panel panelInput = new Panel();
            panelInput.Dock = DockStyle.Fill;
            panelInput.BackColor = Color.White;
            panelInput.Padding = new Padding(15);

            Label lblInput = new Label();
            lblInput.Text = "Input Data Produk";
            lblInput.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblInput.Location = new Point(18, 15);
            lblInput.AutoSize = true;

            panelInput.Controls.Add(lblInput);

            // BARCODE
            AddLabel(panelInput, "Barcode Produk", 65);
            txtBarcode = AddTextBox(panelInput, 88);

            // NAMA PRODUK
            AddLabel(panelInput, "Nama Produk", 135);
            txtNama = AddTextBox(panelInput, 158);

            // KATEGORI
            AddLabel(panelInput, "Kategori", 205);

            cmbKategori = new ComboBox();
            cmbKategori.Location = new Point(18, 228);
            cmbKategori.Width = 290;
            cmbKategori.Height = 30;
            cmbKategori.Font = new Font("Segoe UI", 10);
            cmbKategori.DropDownStyle =
                ComboBoxStyle.DropDownList;

            panelInput.Controls.Add(cmbKategori);

            // HARGA
            AddLabel(panelInput, "Harga Produk (Rp)", 275);
            txtHarga = AddTextBox(panelInput, 298);

            // STOK
            AddLabel(panelInput, "Stok Produk", 345);
            txtStok = AddTextBox(panelInput, 368);

            // TOMBOL
            btnSimpan = CreateButton(
                "SIMPAN", 18, 425,
                Color.FromArgb(39, 174, 96));

            btnUbah = CreateButton(
                "UBAH", 168, 425,
                Color.FromArgb(52, 152, 219));

            btnHapus = CreateButton(
                "HAPUS", 18, 470,
                Color.FromArgb(231, 76, 60));

            btnBersihkan = CreateButton(
                "BERSIHKAN", 168, 470,
                Color.FromArgb(127, 140, 141));

            panelInput.Controls.Add(btnSimpan);
            panelInput.Controls.Add(btnUbah);
            panelInput.Controls.Add(btnHapus);
            panelInput.Controls.Add(btnBersihkan);

            // =====================================
            // PANEL DAFTAR PRODUK
            // =====================================

            Panel panelData = new Panel();
            panelData.Dock = DockStyle.Fill;
            panelData.BackColor = Color.White;
            panelData.Padding = new Padding(12);

            Panel panelDataHeader = new Panel();
            panelDataHeader.Dock = DockStyle.Top;
            panelDataHeader.Height = 55;

            Label lblData = new Label();
            lblData.Text = "Daftar Produk";
            lblData.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblData.Location = new Point(10, 5);
            lblData.AutoSize = true;

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Size = new Size(90, 30);
            btnRefresh.Location = new Point(450, 5);
            btnRefresh.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(52, 73, 94);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;

            panelDataHeader.Controls.Add(lblData);
            panelDataHeader.Controls.Add(btnRefresh);

            // DATAGRIDVIEW
            dgvProduk = new DataGridView();

            dgvProduk.Dock = DockStyle.Fill;
            dgvProduk.ReadOnly = true;
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AllowUserToDeleteRows = false;

            dgvProduk.AutoGenerateColumns = true;

            dgvProduk.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProduk.MultiSelect = false;
            dgvProduk.RowHeadersVisible = false;

            dgvProduk.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProduk.BackgroundColor = Color.White;
            dgvProduk.Font = new Font("Segoe UI", 9);
            dgvProduk.RowTemplate.Height = 32;

            dgvProduk.EnableHeadersVisualStyles = false;

            dgvProduk.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 48, 65);

            dgvProduk.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvProduk.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvProduk.ColumnHeadersHeight = 38;

            panelData.Controls.Add(dgvProduk);
            panelData.Controls.Add(panelDataHeader);

            // MEMASUKKAN PANEL KE LAYOUT
            layout.Controls.Add(panelInput, 0, 0);
            layout.Controls.Add(panelData, 1, 0);

            this.Controls.Add(layout);
            this.Controls.Add(header);
        }

        // =========================================
        // 4. HELPER UNTUK MEMBUAT KOMPONEN
        // =========================================

        private void AddLabel(
            Panel parent, string text, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(18, y);
            lbl.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            lbl.AutoSize = true;

            parent.Controls.Add(lbl);
        }

        private TextBox AddTextBox(Panel parent, int y)
        {
            TextBox txt = new TextBox();

            txt.Location = new Point(18, y);
            txt.Width = 290;
            txt.Font = new Font("Segoe UI", 10);
            txt.BorderStyle = BorderStyle.FixedSingle;

            parent.Controls.Add(txt);

            return txt;
        }

        private Button CreateButton(
            string text, int x, int y, Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(140, 36);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        // =========================================
        // 5. READ - MENAMPILKAN SELURUH PRODUK
        // =========================================

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn =
                    Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            p.ProductID,
                            p.Barcode,
                            p.ProductName,
                            p.CategoryID,
                            c.CategoryName,
                            p.Price,
                            p.Stock
                        FROM Products p
                        INNER JOIN Categories c
                            ON p.CategoryID = c.CategoryID
                        WHERE p.IsActive = 1
                        ORDER BY p.ProductName ASC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);
                        dgvProduk.DataSource = dt;
                    }

                    dgvProduk.Columns["ProductID"].Visible = false;
                    dgvProduk.Columns["CategoryID"].Visible = false;

                    dgvProduk.Columns["Barcode"].HeaderText =
                        "Barcode";

                    dgvProduk.Columns["ProductName"].HeaderText =
                        "Nama Produk";

                    dgvProduk.Columns["CategoryName"].HeaderText =
                        "Kategori";

                    dgvProduk.Columns["Price"].HeaderText =
                        "Harga";

                    dgvProduk.Columns["Stock"].HeaderText =
                        "Stok";

                    dgvProduk.Columns["Price"].DefaultCellStyle.Format =
                        "N0";

                    dgvProduk.Columns["Price"].DefaultCellStyle.FormatProvider =
                        new CultureInfo("id-ID");

                    dgvProduk.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan produk: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // 6. MEMUAT KATEGORI KE COMBOBOX
        // =========================================

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn =
                    Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT CategoryID, CategoryName
                        FROM Categories
                        ORDER BY CategoryName";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        cmbKategori.DataSource = dt;
                        cmbKategori.DisplayMember = "CategoryName";
                        cmbKategori.ValueMember = "CategoryID";

                        if (dt.Rows.Count > 0)
                            cmbKategori.SelectedIndex = 0;
                        else
                            cmbKategori.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat kategori: " + ex.Message
                );
            }
        }

        // =========================================
        // 7. VALIDASI INPUT PRODUK
        // =========================================

        private bool TryGetProductInput(
            out string barcode,
            out string nama,
            out int kategoriID,
            out decimal harga,
            out int stok)
        {
            barcode = txtBarcode.Text.Trim();
            nama = txtNama.Text.Trim();
            kategoriID = 0;
            harga = 0;
            stok = 0;

            if (string.IsNullOrWhiteSpace(barcode))
            {
                MessageBox.Show("Barcode harus diisi!");
                txtBarcode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Nama produk harus diisi!");
                txtNama.Focus();
                return false;
            }

            if (cmbKategori.SelectedValue == null ||
                cmbKategori.SelectedValue is DataRowView)
            {
                MessageBox.Show("Pilih kategori produk!");
                return false;
            }

            kategoriID =
                Convert.ToInt32(cmbKategori.SelectedValue);

            if (!decimal.TryParse(
                txtHarga.Text.Trim(),
                NumberStyles.Number,
                new CultureInfo("id-ID"),
                out harga) || harga < 0)
            {
                MessageBox.Show("Harga produk tidak valid!");
                txtHarga.Focus();
                return false;
            }

            if (!int.TryParse(
                txtStok.Text.Trim(), out stok) || stok < 0)
            {
                MessageBox.Show(
                    "Stok harus berupa angka bulat dan tidak negatif!");

                txtStok.Focus();
                return false;
            }

            return true;
        }

        // =========================================
        // 8. CREATE - MENAMBAHKAN PRODUK
        // =========================================

        private void btnSimpan_Click(
            object sender, EventArgs e)
        {
            string barcode, nama;
            int kategoriID, stok;
            decimal harga;

            if (!TryGetProductInput(
                out barcode,
                out nama,
                out kategoriID,
                out harga,
                out stok))
            {
                return;
            }

            try
            {
                using (SqlConnection conn =
                    Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO Products
                        (
                            Barcode,
                            ProductName,
                            CategoryID,
                            Price,
                            Stock
                        )
                        VALUES
                        (
                            @Barcode,
                            @ProductName,
                            @CategoryID,
                            @Price,
                            @Stock
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@Barcode",
                            SqlDbType.NVarChar, 50
                        ).Value = barcode;

                        cmd.Parameters.Add(
                            "@ProductName",
                            SqlDbType.NVarChar, 150
                        ).Value = nama;

                        cmd.Parameters.Add(
                            "@CategoryID",
                            SqlDbType.Int
                        ).Value = kategoriID;

                        SqlParameter priceParameter =
                            cmd.Parameters.Add(
                                "@Price", SqlDbType.Decimal);

                        priceParameter.Precision = 18;
                        priceParameter.Scale = 2;
                        priceParameter.Value = harga;

                        cmd.Parameters.Add(
                            "@Stock",
                            SqlDbType.Int
                        ).Value = stok;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Produk berhasil ditambahkan!",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearForm();
                LoadProducts();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("Barcode sudah digunakan!");
                }
                else
                {
                    MessageBox.Show(
                        "Gagal menyimpan produk: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan: " + ex.Message);
            }
        }

        // =========================================
        // 9. UPDATE - MENGUBAH PRODUK
        // =========================================

        private void btnUbah_Click(
            object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show(
                    "Pilih produk yang ingin diubah!");
                return;
            }

            string barcode, nama;
            int kategoriID, stok;
            decimal harga;

            if (!TryGetProductInput(
                out barcode,
                out nama,
                out kategoriID,
                out harga,
                out stok))
            {
                return;
            }

            try
            {
                using (SqlConnection conn =
                    Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE Products
                        SET
                            Barcode = @Barcode,
                            ProductName = @ProductName,
                            CategoryID = @CategoryID,
                            Price = @Price,
                            Stock = @Stock,
                            UpdatedAt = SYSDATETIME()
                        WHERE ProductID = @ProductID
                          AND IsActive = 1";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@Barcode",
                            SqlDbType.NVarChar, 50
                        ).Value = barcode;

                        cmd.Parameters.Add(
                            "@ProductName",
                            SqlDbType.NVarChar, 150
                        ).Value = nama;

                        cmd.Parameters.Add(
                            "@CategoryID",
                            SqlDbType.Int
                        ).Value = kategoriID;

                        SqlParameter priceParameter =
                            cmd.Parameters.Add(
                                "@Price", SqlDbType.Decimal);

                        priceParameter.Precision = 18;
                        priceParameter.Scale = 2;
                        priceParameter.Value = harga;

                        cmd.Parameters.Add(
                            "@Stock",
                            SqlDbType.Int
                        ).Value = stok;

                        cmd.Parameters.Add(
                            "@ProductID",
                            SqlDbType.Int
                        ).Value = selectedProductID;

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Produk berhasil diperbarui!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Produk tidak ditemukan atau sudah tidak aktif.");
                        }
                    }
                }

                ClearForm();
                LoadProducts();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Barcode tersebut sudah digunakan!");
                }
                else
                {
                    MessageBox.Show(
                        "Gagal mengubah produk: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan: " + ex.Message);
            }
        }

        // =========================================
        // 10. DELETE - MENONAKTIFKAN PRODUK
        // =========================================

        private void btnHapus_Click(
            object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show(
                    "Pilih produk yang ingin dihapus!");
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin menghapus produk ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn =
                    Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE Products
                        SET
                            IsActive = 0,
                            UpdatedAt = SYSDATETIME()
                        WHERE ProductID = @ProductID
                          AND IsActive = 1";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(
                            "@ProductID",
                            SqlDbType.Int
                        ).Value = selectedProductID;

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show(
                                "Produk berhasil dinonaktifkan!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Produk tidak ditemukan.");
                        }
                    }
                }

                ClearForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus produk: " + ex.Message);
            }
        }

        // =========================================
        // 11. MEMILIH PRODUK DARI DATAGRIDVIEW
        // =========================================

        private void dgvProduk_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvProduk.Rows[e.RowIndex];

            selectedProductID = Convert.ToInt32(
                row.Cells["ProductID"].Value
            );

            txtBarcode.Text =
                row.Cells["Barcode"].Value.ToString();

            txtNama.Text =
                row.Cells["ProductName"].Value.ToString();

            cmbKategori.SelectedValue =
                Convert.ToInt32(
                    row.Cells["CategoryID"].Value
                );

            txtHarga.Text =
                Convert.ToDecimal(
                    row.Cells["Price"].Value
                ).ToString(
                    "0.##",
                    new CultureInfo("id-ID")
                );

            txtStok.Text =
                row.Cells["Stock"].Value.ToString();
        }

        // =========================================
        // 12. MEMBERSIHKAN FORM
        // =========================================

        private void ClearForm()
        {
            selectedProductID = 0;

            txtBarcode.Clear();
            txtNama.Clear();
            txtHarga.Clear();
            txtStok.Clear();

            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;

            dgvProduk.ClearSelection();

            txtBarcode.Focus();
        }

        // =========================================
        // 13. TOMBOL BERSIHKAN
        // =========================================

        private void btnBersihkan_Click(
            object sender, EventArgs e)
        {
            ClearForm();
        }

        // =========================================
        // 14. TOMBOL REFRESH
        // =========================================

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
