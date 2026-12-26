using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Forms
{
    // ================================================================
    // ucBaoCao - Báo cáo doanh thu
    // ================================================================
    public class ucBaoCao : UserControl
    {
        private readonly BaoCaoDAL _dalBC = new BaoCaoDAL();
        private DataGridView dgvDoanhThu, dgvBanChay;
        private DateTimePicker dtpTu, dtpDen;
        private Label lblTongDT, lblTongHD;

        public ucBaoCao()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
        }

        private void BuildUI()
        {
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            pnlTitle.Controls.Add(new Label { Text = "📊  BÁO CÁO & THỐNG KÊ", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(80, 40, 160), AutoSize = true, Location = new Point(20, 14) });

            // Filter bar
            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White, Padding = new Padding(14, 12, 14, 12) };
            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Location = new Point(14, 18) });
            dtpTu = new DateTimePicker { Location = new Point(78, 14), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
            pnlFilter.Controls.Add(dtpTu);
            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Location = new Point(220, 18) });
            dtpDen = new DateTimePicker { Location = new Point(292, 14), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            pnlFilter.Controls.Add(dtpDen);

            var btnXemBC = new Button { Text = "📊 Xem Báo Cáo", Location = new Point(440, 12), Size = new Size(140, 30), BackColor = Color.FromArgb(80, 40, 160), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f) };
            btnXemBC.FlatAppearance.BorderSize = 0;
            btnXemBC.Click += (s, e) => LoadBaoCao();
            pnlFilter.Controls.Add(btnXemBC);

            // Summary cards
            var pnlSummary = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };
            lblTongDT = new Label { Text = "Tổng doanh thu: 0 ₫", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 130, 90), AutoSize = false, Width = 320, Height = 36, Location = new Point(14, 8), BackColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            lblTongHD = new Label { Text = "Tổng hóa đơn: 0", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(52, 120, 200), AutoSize = false, Width = 200, Height = 36, Location = new Point(344, 8), BackColor = Color.White, TextAlign = ContentAlignment.MiddleCenter };
            pnlSummary.Controls.AddRange(new Control[] { lblTongDT, lblTongHD });

            // TabControl for reports
            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };

            // Tab 1: Doanh thu theo ngày
            var tabDT = new TabPage("📅  Doanh Thu Theo Ngày") { BackColor = Color.White };
            dgvDoanhThu = MakeDGV(Color.FromArgb(80, 40, 160));
            dgvDoanhThu.Dock = DockStyle.Fill;
            dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ngay",     HeaderText = "Ngày",         Width = 120 });
            dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoHD",     HeaderText = "Số hóa đơn",   Width = 110 });
            dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { Name = "DoanhThu", HeaderText = "Doanh thu (₫)",FillWeight = 50 });
            tabDT.Controls.Add(dgvDoanhThu);

            // Tab 2: Thuốc bán chạy
            var tabBC = new TabPage("🏆  Thuốc Bán Chạy") { BackColor = Color.White };
            dgvBanChay = MakeDGV(Color.FromArgb(200, 100, 0));
            dgvBanChay.Dock = DockStyle.Fill;
            dgvBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT",         HeaderText = "STT",          Width = 50 });
            dgvBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",    HeaderText = "Tên thuốc",    FillWeight = 30 });
            dgvBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",       HeaderText = "ĐVT",          Width = 65 });
            dgvBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongSoLuong", HeaderText = "Tổng SL bán",  Width = 120 });
            dgvBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongDoanhThu",HeaderText = "Doanh thu (₫)",FillWeight = 25 });
            tabBC.Controls.Add(dgvBanChay);

            tabs.TabPages.Add(tabDT);
            tabs.TabPages.Add(tabBC);

            this.Controls.Add(tabs);
            this.Controls.Add(pnlSummary);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlTitle);

            LoadBaoCao();
        }

        private void LoadBaoCao()
        {
            // Doanh thu
            var dtList = _dalBC.GetDoanhThuTheoNgay(dtpTu.Value, dtpDen.Value);
            dgvDoanhThu.Rows.Clear();
            decimal tongDT = 0; int tongHD = 0;
            foreach (var dt in dtList)
            {
                dgvDoanhThu.Rows.Add(dt.Ngay.ToString("dd/MM/yyyy"), dt.SoHoaDon, dt.DoanhThu.ToString("N0"));
                tongDT += dt.DoanhThu;
                tongHD += dt.SoHoaDon;
            }
            lblTongDT.Text = $"Tổng doanh thu: {tongDT:N0} ₫";
            lblTongHD.Text = $"Tổng hóa đơn: {tongHD}";

            // Bán chạy
            var bcList = _dalBC.GetThuocBanChay(dtpTu.Value, dtpDen.Value, 15);
            dgvBanChay.Rows.Clear();
            int stt = 1;
            foreach (var bc in bcList)
                dgvBanChay.Rows.Add(stt++, bc.TenThuoc, bc.DonVi, bc.TongSoLuong, bc.TongDoanhThu.ToString("N0"));
        }

        private DataGridView MakeDGV(Color hc)
        {
            var d = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            d.ColumnHeadersDefaultCellStyle.BackColor = hc;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.RowTemplate.Height = 28;
            d.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 255);
            return d;
        }
    }

    // ================================================================
    // ucNguoiDung - Quản lý người dùng (Admin only)
    // ================================================================
    public class ucNguoiDung : UserControl
    {
        private readonly NguoiDungDAL _dal = new NguoiDungDAL();
        private DataGridView dgv;
        private List<NguoiDung> _ds;

        public ucNguoiDung()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            pnlTitle.Controls.Add(new Label { Text = "👥  QUẢN LÝ NGƯỜI DÙNG", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(60, 60, 140), AutoSize = true, Location = new Point(20, 14) });

            var pnlTool = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, Padding = new Padding(14, 10, 14, 10) };
            var btnThem = MBtn("➕ Thêm người dùng", Color.FromArgb(0, 123, 94), new Point(14, 10));
            btnThem.Width = 160;
            btnThem.Click += (s, e) =>
            {
                var frm = new frmNguoiDungChiTiet(null);
                if (frm.ShowDialog() == DialogResult.OK) LoadData();
            };
            var btnDoiMK = MBtn("🔑 Đổi mật khẩu", Color.FromArgb(180, 100, 0), new Point(184, 10));
            btnDoiMK.Width = 140;
            btnDoiMK.Click += (s, e) =>
            {
                var frm = new frmDoiMatKhau(Session.CurrentUser.MaNguoiDung);
                frm.ShowDialog();
            };
            pnlTool.Controls.AddRange(new Control[] { btnThem, btnDoiMK });

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 140);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 30;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaNguoiDung",  HeaderText = "Mã",             Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDangNhap",  HeaderText = "Tên đăng nhập", FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoTen",        HeaderText = "Họ tên",         FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "VaiTro",        HeaderText = "Vai trò",       FillWeight = 15 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai",     HeaderText = "Trạng thái",    FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayTao",       HeaderText = "Ngày tạo",      Width = 120 });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 6, 14, 14) };
            pnlGrid.Controls.Add(dgv);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlTool);
            this.Controls.Add(pnlTitle);
        }

        private void LoadData()
        {
            _ds = _dal.GetAll();
            dgv.Rows.Clear();
            foreach (var u in _ds)
                dgv.Rows.Add(u.MaNguoiDung, u.TenDangNhap, u.HoTen, u.VaiTro, u.IsActive ? "Hoạt động" : "Khóa", u.NgayTao.ToString("dd/MM/yyyy"));
        }

        private Button MBtn(string t, Color c, Point l)
        {
            var b = new Button { Text = t, Size = new Size(110, 30), Location = l, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }

    public class frmNguoiDungChiTiet : Form
    {
        private readonly NguoiDungDAL _dal = new NguoiDungDAL();
        private TextBox txtTenDN, txtMatKhau, txtHoTen;
        private ComboBox cboVaiTro;

        public frmNguoiDungChiTiet(NguoiDung nd)
        {
            this.Text = "Thêm người dùng mới";
            this.Size = new Size(400, 280); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.BackColor = Color.White; this.Font = new Font("Segoe UI", 9.5f);

            int y = 16;
            AddRow("Tên đăng nhập *", out txtTenDN,  ref y, 220);
            AddRow("Mật khẩu *",      out txtMatKhau, ref y, 220);
            txtMatKhau.PasswordChar = '●';
            AddRow("Họ tên *",        out txtHoTen,   ref y, 220);

            this.Controls.Add(new Label { Text = "Vai trò:", AutoSize = true, Location = new Point(16, y + 3) });
            cboVaiTro = new ComboBox { Location = new Point(130, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new[] { "NhanVien", "Admin" });
            cboVaiTro.SelectedIndex = 0;
            this.Controls.Add(cboVaiTro); y += 36;

            var btnOK = new Button { Text = "✔ Thêm", DialogResult = DialogResult.OK, Size = new Size(100, 34), Location = new Point(180, y), BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOK.FlatAppearance.BorderSize = 0;
            var btnC = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Size = new Size(80, 34), Location = new Point(290, y) };
            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTenDN.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
                { MessageBox.Show("Vui lòng nhập đầy đủ!"); this.DialogResult = DialogResult.None; return; }
                var u = new NguoiDung { TenDangNhap = txtTenDN.Text.Trim(), MatKhau = txtMatKhau.Text, HoTen = txtHoTen.Text.Trim(), VaiTro = cboVaiTro.SelectedItem.ToString() };
                try { _dal.ThemNguoiDung(u); }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); this.DialogResult = DialogResult.None; }
            };
            this.Controls.AddRange(new Control[] { btnOK, btnC });
            this.AcceptButton = btnOK; this.CancelButton = btnC;
        }

        private void AddRow(string label, out TextBox txt, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = label + ":", AutoSize = true, Location = new Point(16, y + 3) });
            txt = new TextBox { Location = new Point(130, y), Width = w, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 34;
        }
    }

    public class frmDoiMatKhau : Form
    {
        private readonly NguoiDungDAL _dal = new NguoiDungDAL();
        private int _maNguoiDung;
        private TextBox txtCu, txtMoi, txtNhapLai;

        public frmDoiMatKhau(int maNguoiDung)
        {
            _maNguoiDung = maNguoiDung;
            this.Text = "Đổi Mật Khẩu"; this.Size = new Size(360, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.BackColor = Color.White; this.Font = new Font("Segoe UI", 9.5f);

            int y = 16;
            AddRow("Mật khẩu cũ:", out txtCu, ref y);
            AddRow("Mật khẩu mới:", out txtMoi, ref y);
            AddRow("Nhập lại:",     out txtNhapLai, ref y);
            foreach (var t in new[] { txtCu, txtMoi, txtNhapLai }) t.PasswordChar = '●';

            var btnOK = new Button { Text = "✔ Đổi mật khẩu", Location = new Point(130, y), Size = new Size(130, 32), BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += (s, e) =>
            {
                if (txtMoi.Text != txtNhapLai.Text) { MessageBox.Show("Mật khẩu nhập lại không khớp!"); return; }
                if (_dal.DoiMatKhau(_maNguoiDung, txtCu.Text, txtMoi.Text))
                { MessageBox.Show("✔ Đổi mật khẩu thành công!"); this.Close(); }
                else MessageBox.Show("✗ Mật khẩu cũ không đúng!");
            };
            this.Controls.Add(btnOK);
        }

        private void AddRow(string lbl, out TextBox txt, ref int y)
        {
            this.Controls.Add(new Label { Text = lbl, AutoSize = true, Location = new Point(16, y + 3) });
            txt = new TextBox { Location = new Point(130, y), Width = 200, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 34;
        }
    }
}
