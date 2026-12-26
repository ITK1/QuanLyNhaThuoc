using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.Forms
{
    public class frmMain : Form
    {
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Label lblTenNhaThuoc;
        private Label lblNguoiDung;
        private Label lblThoiGian;
        private Timer timerClock;

        // Sidebar buttons
        private Button btnTrangChu;
        private Button btnBanHang;
        private Button btnQuanLyThuoc;
        private Button btnNhapHang;
        private Button btnKiemKho;
        private Button btnHanSuDung;
        private Button btnNhaCungCap;
        private Button btnBaoCao;
        private Button btnNguoiDung;
        private Button btnCaiDat;
        private Button btnDangXuat;

        private Button _activeBtn;
        private UserControl _currentView;

        public frmMain()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Text            = "Phần Mềm Quản Lý Nhà Thuốc";
            this.WindowState     = FormWindowState.Maximized;
            this.MinimumSize     = new Size(1200, 700);
            this.BackColor       = Color.FromArgb(245, 247, 250);
            this.Font            = new Font("Segoe UI", 9.5f);
            this.StartPosition   = FormStartPosition.CenterScreen;

            // ---- Header ----
            pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 56,
                BackColor = Color.FromArgb(0, 123, 94)
            };

            lblTenNhaThuoc = new Label
            {
                Text      = "💊 " + ConfigurationManager.AppSettings["TenNhaThuoc"],
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                AutoSize  = true,
                Location  = new Point(230, 14)
            };

            lblNguoiDung = new Label
            {
                Text      = $"👤 {Session.CurrentUser?.HoTen} ({Session.CurrentUser?.VaiTro})",
                ForeColor = Color.FromArgb(200, 255, 230),
                Font      = new Font("Segoe UI", 9f),
                AutoSize  = true,
                Location  = new Point(0, 0)  // set in resize
            };

            lblThoiGian = new Label
            {
                Text      = DateTime.Now.ToString("HH:mm - dd/MM/yyyy"),
                ForeColor = Color.FromArgb(180, 240, 210),
                Font      = new Font("Segoe UI", 9f),
                AutoSize  = true
            };

            timerClock = new Timer { Interval = 1000, Enabled = true };
            timerClock.Tick += (s, e) =>
            {
                lblThoiGian.Text = DateTime.Now.ToString("HH:mm:ss  dd/MM/yyyy");
                PositionHeaderLabels();
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTenNhaThuoc, lblNguoiDung, lblThoiGian });
            pnlHeader.Resize += (s, e) => PositionHeaderLabels();

            // ---- Sidebar ----
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 210,
                BackColor = Color.FromArgb(26, 35, 50)
            };

            // Logo area
            var pnlLogo = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 56,
                BackColor = Color.FromArgb(0, 100, 75)
            };
            var lblLogo = new Label
            {
                Text      = "MENU",
                ForeColor = Color.FromArgb(150, 200, 170),
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                AutoSize  = false, Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(pnlLogo);

            int y = 60;
            btnTrangChu   = CreateSidebarBtn("🏠  Trang Chủ",      ref y);
            btnBanHang    = CreateSidebarBtn("🛒  Bán Thuốc",       ref y);
            btnQuanLyThuoc = CreateSidebarBtn("💊  Quản Lý Thuốc",  ref y);
            btnNhapHang   = CreateSidebarBtn("📦  Nhập Hàng",       ref y);
            btnKiemKho    = CreateSidebarBtn("📋  Kiểm Kho",        ref y);
            btnHanSuDung  = CreateSidebarBtn("⏰  Hạn Sử Dụng",     ref y);
            btnNhaCungCap = CreateSidebarBtn("🏭  Nhà Cung Cấp",    ref y);
            btnBaoCao     = CreateSidebarBtn("📊  Báo Cáo",         ref y);

            // Separator
            y += 10;
            var sep = new Panel { Location = new Point(15, y), Size = new Size(180, 1), BackColor = Color.FromArgb(60, 80, 70) };
            pnlSidebar.Controls.Add(sep);
            y += 10;

            if (Session.IsAdmin)
                btnNguoiDung = CreateSidebarBtn("👥  Người Dùng", ref y);

            btnCaiDat  = CreateSidebarBtn("⚙  Cài Đặt",      ref y);

            // Logout at bottom
            btnDangXuat = new Button
            {
                Text      = "🚪  Đăng Xuất",
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(210, 44),
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(255, 120, 100),
                BackColor = Color.FromArgb(26, 35, 50),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(18, 0, 0, 0),
                Cursor    = Cursors.Hand,
                Dock      = DockStyle.Bottom
            };
            btnDangXuat.FlatAppearance.BorderSize     = 0;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 30, 30);
            btnDangXuat.Click += BtnDangXuat_Click;
            pnlSidebar.Controls.Add(btnDangXuat);

            // Hook events
            btnTrangChu.Click    += (s, e) => { SetActive(btnTrangChu);    LoadDashboard(); };
            btnBanHang.Click     += (s, e) => { SetActive(btnBanHang);     LoadView(new ucBanHang()); };
            btnQuanLyThuoc.Click += (s, e) => { SetActive(btnQuanLyThuoc); LoadView(new ucQuanLyThuoc()); };
            btnNhapHang.Click    += (s, e) => { SetActive(btnNhapHang);    LoadView(new ucNhapHang()); };
            btnKiemKho.Click     += (s, e) => { SetActive(btnKiemKho);     LoadView(new ucKiemKho()); };
            btnHanSuDung.Click   += (s, e) => { SetActive(btnHanSuDung);   LoadView(new ucHanSuDung()); };
            btnNhaCungCap.Click  += (s, e) => { SetActive(btnNhaCungCap);  LoadView(new ucNhaCungCap()); };
            btnBaoCao.Click      += (s, e) => { SetActive(btnBaoCao);      LoadView(new ucBaoCao()); };
            if (btnNguoiDung != null)
                btnNguoiDung.Click += (s, e) => { SetActive(btnNguoiDung); LoadView(new ucNguoiDung()); };

            // ---- Content area ----
            pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding   = new Padding(0)
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlHeader);

            SetActive(btnTrangChu);
        }

        private Button CreateSidebarBtn(string text, ref int y)
        {
            var btn = new Button
            {
                Text      = text,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(210, 44),
                Location  = new Point(0, y),
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(190, 210, 200),
                BackColor = Color.FromArgb(26, 35, 50),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(18, 0, 0, 0),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize           = 0;
            btn.FlatAppearance.MouseOverBackColor    = Color.FromArgb(0, 80, 60);
            pnlSidebar.Controls.Add(btn);
            y += 46;
            return btn;
        }

        private void SetActive(Button btn)
        {
            if (_activeBtn != null)
            {
                _activeBtn.BackColor = Color.FromArgb(26, 35, 50);
                _activeBtn.ForeColor = Color.FromArgb(190, 210, 200);
                _activeBtn.Font      = new Font("Segoe UI", 9.5f);
            }
            _activeBtn           = btn;
            btn.BackColor        = Color.FromArgb(0, 123, 94);
            btn.ForeColor        = Color.White;
            btn.Font             = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }

        private void LoadView(UserControl uc)
        {
            pnlContent.Controls.Clear();
            _currentView = uc;
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void LoadDashboard()
        {
            var dash = new ucDashboard
            {
                OnNavigateBanHang  = () => { SetActive(btnBanHang);    LoadView(new ucBanHang()); },
                OnNavigateNhapHang = () => { SetActive(btnNhapHang);   LoadView(new ucNhapHang()); },
                OnNavigateKiemKho  = () => { SetActive(btnKiemKho);    LoadView(new ucKiemKho()); },
                OnNavigateBaoCao   = () => { SetActive(btnBaoCao);     LoadView(new ucBaoCao()); }
            };
            LoadView(dash);
        }

        private void PositionHeaderLabels()
        {
            int w = pnlHeader.Width;
            lblNguoiDung.Location = new Point(w - lblNguoiDung.Width - 200, 20);
            lblThoiGian.Location  = new Point(w - lblThoiGian.Width - 10,  20);
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.Logout();
                timerClock.Stop();
                Application.Restart();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}
