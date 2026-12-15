
using System;
using System.Drawing;
using System.Windows.Forms;

namespace POS_Supermarket
{
    public class FrmMenu : Form
    {
        public FrmMenu()
        {
            this.Text = "POS Supermarket - Menu Utama";
            this.Size = new Size(1000, 650);
            this.MinimumSize = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            BuildUI();
        }

        // =========================================
        // 1. MEMBUAT TAMPILAN MENU UTAMA
        // =========================================

        private void BuildUI()
        {
            // HEADER
            Panel header = new Panel();

            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.FromArgb(35, 48, 65);

            Label lblTitle = new Label();

            lblTitle.Text = "POS SUPERMARKET";
            lblTitle.Font =
                new Font("Segoe UI", 24, FontStyle.Bold);

            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(35, 18);
            lblTitle.AutoSize = true;

            Label lblSubtitle = new Label();

            lblSubtitle.Text =
                "Point of Sale Management System";

            lblSubtitle.Font =
                new Font("Segoe UI", 11);

            lblSubtitle.ForeColor = Color.WhiteSmoke;
            lblSubtitle.Location = new Point(39, 65);
            lblSubtitle.AutoSize = true;

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);

            // PANEL UTAMA
            Panel content = new Panel();

            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(35);

            Label lblWelcome = new Label();

            lblWelcome.Text = "SELAMAT DATANG";
            lblWelcome.Font =
                new Font("Segoe UI", 20, FontStyle.Bold);

            lblWelcome.ForeColor =
                Color.FromArgb(35, 48, 65);

            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(35, 45);

            Label lblInstruction = new Label();

            lblInstruction.Text =
                "Silakan pilih menu yang ingin Anda buka.";

            lblInstruction.Font =
                new Font("Segoe UI", 11);

            lblInstruction.ForeColor = Color.DimGray;
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(38, 90);

            // TOMBOL MANAJEMEN PRODUK
            Button btnProduk = CreateMenuButton(
                "MANAJEMEN PRODUK",
                "Tambah, ubah, hapus, dan lihat data produk",
                Color.FromArgb(52, 152, 219)
            );

            btnProduk.Location = new Point(45, 165);

            btnProduk.Click += (sender, e) =>
            {
                OpenChildForm(new FrmProduk());
            };

            // TOMBOL TRANSAKSI KASIR
            Button btnTransaksi = CreateMenuButton(
                "TRANSAKSI KASIR",
                "Kelola keranjang, pembayaran, dan checkout",
                Color.FromArgb(39, 174, 96)
            );

            btnTransaksi.Location = new Point(495, 165);

            btnTransaksi.Click += (sender, e) =>
            {
                OpenChildForm(new FrmTransaksi());
            };

            // INFORMASI FOOTER
            Label lblFooter = new Label();

            lblFooter.Text =
                "POS Supermarket | C# Windows Forms | SQL Server";

            lblFooter.Font =
                new Font("Segoe UI", 9);

            lblFooter.ForeColor = Color.Gray;
            lblFooter.AutoSize = true;

            lblFooter.Location = new Point(35, 440);

            content.Controls.Add(lblWelcome);
            content.Controls.Add(lblInstruction);
            content.Controls.Add(btnProduk);
            content.Controls.Add(btnTransaksi);
            content.Controls.Add(lblFooter);

            this.Controls.Add(content);
            this.Controls.Add(header);
        }

        // =========================================
        // 2. MEMBUAT TOMBOL MENU
        // =========================================

        private Button CreateMenuButton(
            string title,
            string description,
            Color color)
        {
            Button btn = new Button();

            btn.Size = new Size(400, 190);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Cursor = Cursors.Hand;

            btn.Text = title + "\n\n" + description;

            btn.Font =
                new Font("Segoe UI", 13, FontStyle.Bold);

            btn.TextAlign = ContentAlignment.MiddleCenter;

            return btn;
        }

        // =========================================
        // 3. MEMBUKA FORM LAIN
        // =========================================

        private void OpenChildForm(Form childForm)
        {
            // Sembunyikan menu utama
            this.Hide();

            // Ketika form anak ditutup, tampilkan menu utama
            childForm.FormClosed += (sender, e) =>
            {
                this.Show();
                this.Activate();
            };

            childForm.Show();
        }
    }
}
