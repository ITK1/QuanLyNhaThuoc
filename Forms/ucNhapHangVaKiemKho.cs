using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Forms
{
    // ================================================================
    // ucNhapHang - Nhập hàng từ nhà cung cấp
    // ================================================================
    public class ucNhapHang : UserControl
    {
        private readonly PhieuNhapDAL _pnDAL  = new PhieuNhapDAL();
        private readonly ThuocDAL     _thuocDAL = new ThuocDAL();
        private readonly NhaCungCapDAL _nccDAL  = new NhaCungCapDAL();

        private DataGridView dgvPhieuNhap, dgvChiTiet, dgvThem;
        private ComboBox cboNCC;
        private DateTimePicker dtpNgayNhap;
        private TextBox txtGhiChu, txtTimThuoc;
        private NumericUpDown numSL;
        private TextBox txtGiaNhap, txtSoLo;
        private DateTimePicker dtpHetHan;
        private Button btnLuuPhieu;

        private List<ChiTietPhieuNhap> _dsChiTiet = new List<ChiTietPhieuNhap>();

        public ucNhapHang()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
            LoadPhieuNhap();
        }

        private void BuildUI()
        {
            var pnlTitle = TitlePanel("📦  NHẬP HÀNG", Color.FromArgb(52, 120, 200));

            // TabControl: Danh sách phiếu / Tạo phiếu mới
            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };
            tabs.TabPages.Add(BuildTabDanhSach());
            tabs.TabPages.Add(BuildTabTaoPhieu());

            this.Controls.Add(tabs);
            this.Controls.Add(pnlTitle);
        }

        private TabPage BuildTabDanhSach()
        {
            var tab = new TabPage("📋  Danh Sách Phiếu Nhập") { BackColor = Color.White, Padding = new Padding(10) };

            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(8) };
            var lblTu = new Label { Text = "Từ ngày:", AutoSize = true, Location = new Point(8, 16) };
            var dtpTu = new DateTimePicker { Location = new Point(70, 12), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            var lblDen = new Label { Text = "Đến:", AutoSize = true, Location = new Point(210, 16) };
            var dtpDen = new DateTimePicker { Location = new Point(245, 12), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            var btnLoc = new Button { Text = "🔍 Lọc", Location = new Point(385, 10), Size = new Size(80, 28), BackColor = Color.FromArgb(52, 120, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLoc.FlatAppearance.BorderSize = 0;
            btnLoc.Click += (s, e) => LoadPhieuNhap(dtpTu.Value, dtpDen.Value);
            pnlFilter.Controls.AddRange(new Control[] { lblTu, dtpTu, lblDen, dtpDen, btnLoc });

            dgvPhieuNhap = MakeDGV();
            dgvPhieuNhap.Dock = DockStyle.Top;
            dgvPhieuNhap.Height = 220;
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaPhieuNhap", HeaderText = "Mã PN",        Width = 70 });
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayNhap",    HeaderText = "Ngày nhập",    Width = 120 });
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNCC",      HeaderText = "Nhà cung cấp", Width = 200 });
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongTien",    HeaderText = "Tổng tiền",    Width = 120 });
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "NguoiNhap",   HeaderText = "Người nhập",   Width = 130 });
            dgvPhieuNhap.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu",      HeaderText = "Ghi chú" });
            dgvPhieuNhap.SelectionChanged += (s, e) => LoadChiTietPhieu();

            dgvChiTiet = MakeDGV();
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",  HeaderText = "Tên thuốc",    Width = 200 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",     HeaderText = "ĐVT",          Width = 60 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLo",      HeaderText = "Số lô",        Width = 100 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayHH",    HeaderText = "Hạn dùng",     Width = 110 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong",   HeaderText = "Số lượng",     Width = 80 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap",   HeaderText = "Giá nhập",     Width = 100 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "Thành tiền" });

            tab.Controls.Add(dgvChiTiet);
            var lblCT = new Label { Text = "Chi tiết phiếu nhập:", Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray, Padding = new Padding(4, 6, 0, 0) };
            tab.Controls.Add(lblCT);
            tab.Controls.Add(dgvPhieuNhap);
            tab.Controls.Add(pnlFilter);
            return tab;
        }

        private TabPage BuildTabTaoPhieu()
        {
            var tab = new TabPage("➕  Tạo Phiếu Nhập Mới") { BackColor = Color.White, Padding = new Padding(14) };

            var pnlInfo = new Panel { Dock = DockStyle.Top, Height = 60 };
            pnlInfo.Controls.Add(new Label { Text = "Nhà cung cấp:", AutoSize = true, Location = new Point(0, 18) });
            cboNCC = new ComboBox { Location = new Point(105, 14), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            var dsNCC = _nccDAL.GetAll(true);
            cboNCC.DataSource = dsNCC; cboNCC.DisplayMember = "TenNCC"; cboNCC.ValueMember = "MaNCC";
            pnlInfo.Controls.Add(cboNCC);

            pnlInfo.Controls.Add(new Label { Text = "Ngày nhập:", AutoSize = true, Location = new Point(370, 18) });
            dtpNgayNhap = new DateTimePicker { Location = new Point(445, 14), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            pnlInfo.Controls.Add(dtpNgayNhap);

            pnlInfo.Controls.Add(new Label { Text = "Ghi chú:", AutoSize = true, Location = new Point(590, 18) });
            txtGhiChu = new TextBox { Location = new Point(645, 14), Width = 250, BorderStyle = BorderStyle.FixedSingle };
            pnlInfo.Controls.Add(txtGhiChu);

            // Add medicine row
            var pnlAdd = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(245, 248, 252), Padding = new Padding(6) };
            int x = 6;
            pnlAdd.Controls.Add(new Label { Text = "Tên thuốc:", AutoSize = true, Location = new Point(x, 20) });
            txtTimThuoc = new TextBox { Location = new Point(x + 70, 16), Width = 200, BorderStyle = BorderStyle.FixedSingle, Text = "" };
            txtTimThuoc.TextChanged += OnTimThuocChanged;
            pnlAdd.Controls.Add(txtTimThuoc);

            x += 280;
            pnlAdd.Controls.Add(new Label { Text = "SL:", AutoSize = true, Location = new Point(x, 20) });
            numSL = new NumericUpDown { Location = new Point(x + 25, 16), Width = 65, Minimum = 1, Maximum = 99999, Value = 1 };
            pnlAdd.Controls.Add(numSL);

            x += 100;
            pnlAdd.Controls.Add(new Label { Text = "Giá nhập:", AutoSize = true, Location = new Point(x, 20) });
            txtGiaNhap = new TextBox { Location = new Point(x + 65, 16), Width = 100, BorderStyle = BorderStyle.FixedSingle, Text = "0" };
            pnlAdd.Controls.Add(txtGiaNhap);

            x += 175;
            pnlAdd.Controls.Add(new Label { Text = "Số lô:", AutoSize = true, Location = new Point(x, 20) });
            txtSoLo = new TextBox { Location = new Point(x + 45, 16), Width = 100, BorderStyle = BorderStyle.FixedSingle };
            pnlAdd.Controls.Add(txtSoLo);

            x += 155;
            pnlAdd.Controls.Add(new Label { Text = "Hạn dùng:", AutoSize = true, Location = new Point(x, 20) });
            dtpHetHan = new DateTimePicker { Location = new Point(x + 65, 16), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(2) };
            pnlAdd.Controls.Add(dtpHetHan);

            x += 195;
            var btnThemDong = new Button { Text = "➕ Thêm", Location = new Point(x, 14), Size = new Size(80, 28), BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThemDong.FlatAppearance.BorderSize = 0;
            btnThemDong.Click += BtnThemDong_Click;
            pnlAdd.Controls.Add(btnThemDong);

            // Grid chi tiết
            dgvThem = MakeDGV();
            dgvThem.Dock = DockStyle.Fill;
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaThuoc",  HeaderText = "Mã",        Width = 55 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc", HeaderText = "Tên thuốc", Width = 200 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLo",     HeaderText = "Số lô",     Width = 100 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "HetHan",   HeaderText = "Hạn dùng",  Width = 100 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong",  HeaderText = "SL",        Width = 65 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap",  HeaderText = "Giá nhập",  Width = 100 });
            dgvThem.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien",HeaderText = "Thành tiền",Width = 120 });
            var btnXoaDong = new DataGridViewButtonColumn { HeaderText = "Xóa", Text = "✕", UseColumnTextForButtonValue = true, Width = 40 };
            dgvThem.Columns.Add(btnXoaDong);
            dgvThem.CellClick += (s, e) => { if (e.RowIndex >= 0 && e.ColumnIndex == dgvThem.Columns.Count - 1) { _dsChiTiet.RemoveAt(e.RowIndex); RefreshDgvThem(); } };

            // Bottom bar
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 50 };
            var lblTong = new Label { Text = "Tổng tiền: 0 ₫", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 123, 94), AutoSize = true, Location = new Point(0, 14) };
            btnLuuPhieu = new Button { Text = "💾 LƯU PHIẾU NHẬP", Location = new Point(300, 10), Size = new Size(180, 34), Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(52, 120, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLuuPhieu.FlatAppearance.BorderSize = 0;
            btnLuuPhieu.Click += (s, e) =>
            {
                if (_dsChiTiet.Count == 0) { MessageBox.Show("Chưa có hàng!"); return; }
                decimal tong = 0; foreach (var ct in _dsChiTiet) tong += ct.ThanhTien;
                var pn = new PhieuNhap { MaNCC = cboNCC.SelectedValue as int?, NgayNhap = dtpNgayNhap.Value, TongTien = tong, GhiChu = txtGhiChu.Text.Trim(), NguoiNhap = Session.CurrentUser?.HoTen };
                try { _pnDAL.TaoPhieuNhap(pn, _dsChiTiet); MessageBox.Show("✔ Lưu phiếu nhập thành công!"); _dsChiTiet.Clear(); RefreshDgvThem(); lblTong.Text = "Tổng tiền: 0 ₫"; }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            };
            pnlBottom.Controls.AddRange(new Control[] { lblTong, btnLuuPhieu });

            // Wire total label update
            _dsChiTiet = new List<ChiTietPhieuNhap>();

            tab.Controls.Add(dgvThem);
            tab.Controls.Add(pnlAdd);
            tab.Controls.Add(pnlBottom);
            tab.Controls.Add(pnlInfo);
            return tab;
        }

        private List<Thuoc> _dsThuocSearch;
        private void OnTimThuocChanged(object sender, EventArgs e)
        {
            _dsThuocSearch = _thuocDAL.TimKiem(txtTimThuoc.Text.Trim());
        }

        private void BtnThemDong_Click(object sender, EventArgs e)
        {
            if (_dsThuocSearch == null || _dsThuocSearch.Count == 0) { MessageBox.Show("Không tìm thấy thuốc!"); return; }
            var t = _dsThuocSearch[0];
            decimal gia = 0; decimal.TryParse(txtGiaNhap.Text.Replace(",", ""), out gia);
            int sl = (int)numSL.Value;
            _dsChiTiet.Add(new ChiTietPhieuNhap { MaThuoc = t.MaThuoc, TenThuoc = t.TenThuoc, DonVi = t.DonVi, SoLuong = sl, GiaNhap = gia, ThanhTien = sl * gia, NgayHetHan = dtpHetHan.Value, SoLo = txtSoLo.Text.Trim() });
            RefreshDgvThem();
            txtTimThuoc.Clear(); txtSoLo.Clear(); numSL.Value = 1; txtGiaNhap.Text = "0";
        }

        private void RefreshDgvThem()
        {
            dgvThem.Rows.Clear();
            foreach (var ct in _dsChiTiet)
                dgvThem.Rows.Add(ct.MaThuoc, ct.TenThuoc, ct.SoLo, ct.NgayHetHan.ToString("dd/MM/yyyy"), ct.SoLuong, ct.GiaNhap.ToString("N0"), ct.ThanhTien.ToString("N0"));
        }

        private void LoadPhieuNhap(DateTime? tu = null, DateTime? den = null)
        {
            var list = _pnDAL.GetAll(tu, den);
            dgvPhieuNhap.Rows.Clear();
            foreach (var pn in list)
                dgvPhieuNhap.Rows.Add(pn.MaPhieuNhap, pn.NgayNhap.ToString("dd/MM/yyyy HH:mm"), pn.TenNCC, pn.TongTien.ToString("N0") + " ₫", pn.NguoiNhap, pn.GhiChu);
        }

        private void LoadChiTietPhieu()
        {
            if (dgvPhieuNhap.CurrentRow == null) return;
            int id = (int)dgvPhieuNhap.CurrentRow.Cells["MaPhieuNhap"].Value;
            var list = _pnDAL.GetChiTiet(id);
            dgvChiTiet.Rows.Clear();
            foreach (var ct in list)
                dgvChiTiet.Rows.Add(ct.TenThuoc, ct.DonVi, ct.SoLo, ct.NgayHetHan.ToString("dd/MM/yyyy"), ct.SoLuong, ct.GiaNhap.ToString("N0"), ct.ThanhTien.ToString("N0"));
        }

        private DataGridView MakeDGV()
        {
            var d = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 120, 200);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.RowTemplate.Height = 28;
            return d;
        }

        private Panel TitlePanel(string text, Color color)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            p.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(20, 14) });
            return p;
        }
    }

    // ================================================================
    // ucKiemKho - Kiểm kho tồn
    // ================================================================
    public class ucKiemKho : UserControl
    {
        private readonly ThuocDAL   _thuocDAL = new ThuocDAL();
        private readonly LoThuocDAL _loDAL    = new LoThuocDAL();

        public ucKiemKho()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
        }

        private void BuildUI()
        {
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            pnlTitle.Controls.Add(new Label { Text = "📋  KIỂM KHO", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(120, 80, 180), AutoSize = true, Location = new Point(20, 14) });

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };

            // Tab 1: Tồn kho theo thuốc
            var tabTon = new TabPage("📦  Tồn Kho Tổng Hợp") { BackColor = Color.White };
            var dgvTon = MakeDGV(Color.FromArgb(120, 80, 180));
            dgvTon.Dock = DockStyle.Fill;
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaThuoc",    HeaderText = "Mã",           Width = 60 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",   HeaderText = "Tên thuốc",    FillWeight = 30 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDanhMuc", HeaderText = "Danh mục",     FillWeight = 15 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",      HeaderText = "ĐVT",          Width = 70 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap",    HeaderText = "Giá nhập",     FillWeight = 12 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBan",     HeaderText = "Giá bán",      FillWeight = 12 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon", HeaderText = "Tồn kho",      FillWeight = 12 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaTriTon",  HeaderText = "Giá trị tồn",  FillWeight = 14 });
            dgvTon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai",  HeaderText = "Trạng thái",   FillWeight = 12 });

            var thuocList = _thuocDAL.GetAll(true);
            foreach (var t in thuocList)
            {
                decimal gt = t.SoLuongTon * t.GiaNhap;
                string tt = t.SoLuongTon == 0 ? "Hết hàng" : t.SoLuongTon <= 20 ? "Sắp hết" : "Còn hàng";
                int ridx = dgvTon.Rows.Add(t.MaThuoc, t.TenThuoc, t.TenDanhMuc, t.DonVi, t.GiaNhap.ToString("N0"), t.GiaBan.ToString("N0"), t.SoLuongTon, gt.ToString("N0"), tt);
                if (t.SoLuongTon == 0)     dgvTon.Rows[ridx].DefaultCellStyle.BackColor = Color.FromArgb(255, 210, 210);
                else if (t.SoLuongTon <= 20) dgvTon.Rows[ridx].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            }
            tabTon.Controls.Add(dgvTon);

            // Tab 2: Chi tiết theo lô
            var tabLo = new TabPage("🗃  Chi Tiết Lô Hàng") { BackColor = Color.White };
            var dgvLo = MakeDGV(Color.FromArgb(120, 80, 180));
            dgvLo.Dock = DockStyle.Fill;
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaLo",       HeaderText = "Mã lô",        Width = 60 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",   HeaderText = "Tên thuốc",    FillWeight = 25 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLoSX",     HeaderText = "Số lô SX",     FillWeight = 14 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayHH",     HeaderText = "Hạn dùng",     Width = 100 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongNhap",HeaderText = "SL nhập",      Width = 80 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon", HeaderText = "SL còn",       Width = 80 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap",    HeaderText = "Giá nhập",     FillWeight = 14 });
            dgvLo.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayNhap",   HeaderText = "Ngày nhập",    Width = 110 });

            var loList = _loDAL.GetTatCa();
            foreach (var lo in loList)
                dgvLo.Rows.Add(lo.MaLo, lo.TenThuoc, lo.SoLoSX, lo.NgayHetHan.ToString("dd/MM/yyyy"), lo.SoLuongNhap, lo.SoLuongTon, lo.GiaNhap.ToString("N0"), lo.NgayNhap.ToString("dd/MM/yyyy"));
            tabLo.Controls.Add(dgvLo);

            tabs.TabPages.Add(tabTon);
            tabs.TabPages.Add(tabLo);

            this.Controls.Add(tabs);
            this.Controls.Add(pnlTitle);
        }

        private DataGridView MakeDGV(Color headerColor)
        {
            var d = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            d.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.RowTemplate.Height = 28;
            d.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 255);
            return d;
        }
    }

    // ================================================================
    // ucHanSuDung - Quản lý hạn sử dụng
    // ================================================================
    public class ucHanSuDung : UserControl
    {
        private readonly LoThuocDAL _loDAL = new LoThuocDAL();

        public ucHanSuDung()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
        }

        private void BuildUI()
        {
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            pnlTitle.Controls.Add(new Label { Text = "⏰  HẠN SỬ DỤNG", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(200, 80, 0), AutoSize = true, Location = new Point(20, 14) });

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };

            foreach (var (label, days, color) in new[]
            {
                ("🔴  Đã Hết Hạn",    -1,  Color.FromArgb(200, 60, 60)),
                ("🟠  Còn < 30 ngày", 30,  Color.FromArgb(200, 100, 0)),
                ("🟡  Còn < 90 ngày", 90,  Color.FromArgb(180, 140, 0)),
                ("🟢  Tất Cả",        3650,Color.FromArgb(0, 130, 90))
            })
            {
                var tab = new TabPage(label) { BackColor = Color.White };
                var dgv = MakeDGV(color);
                dgv.Dock = DockStyle.Fill;
                AddColumns(dgv);

                var loList = days == -1
                    ? _loDAL.GetSapHetHan(0)
                    : _loDAL.GetSapHetHan(days);

                foreach (var lo in loList)
                {
                    if (days == -1 && !lo.DaHetHan) continue;
                    if (days != -1 && days != 3650 && lo.DaHetHan) continue;

                    int ridx = dgv.Rows.Add(lo.MaLo, lo.TenThuoc, lo.SoLoSX,
                        lo.NgayHetHan.ToString("dd/MM/yyyy"),
                        lo.SoNgayConLai < 0 ? "ĐÃ HẾT HẠN" : lo.SoNgayConLai + " ngày",
                        lo.SoLuongTon);

                    var row = dgv.Rows[ridx];
                    if (lo.DaHetHan)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    else if (lo.SoNgayConLai <= 30)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 225, 190);
                    else if (lo.SoNgayConLai <= 90)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 200);
                }

                tab.Controls.Add(dgv);
                tabs.TabPages.Add(tab);
            }

            this.Controls.Add(tabs);
            this.Controls.Add(pnlTitle);
        }

        private void AddColumns(DataGridView dgv)
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaLo",      HeaderText = "Mã lô",     Width = 65 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",  HeaderText = "Tên thuốc", FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLoSX",    HeaderText = "Số lô SX",  FillWeight = 16 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayHH",    HeaderText = "Hạn dùng",  Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ConLai",    HeaderText = "Còn lại",   FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "SLTon",     HeaderText = "SL tồn",    Width = 80 });
        }

        private DataGridView MakeDGV(Color hc)
        {
            var d = new DataGridView { ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            d.ColumnHeadersDefaultCellStyle.BackColor = hc;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.RowTemplate.Height = 28;
            return d;
        }
    }

    // ================================================================
    // ucNhaCungCap - Quản lý nhà cung cấp
    // ================================================================
    public class ucNhaCungCap : UserControl
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();
        private DataGridView dgv;
        private List<NhaCungCap> _ds;

        public ucNhaCungCap()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            pnlTitle.Controls.Add(new Label { Text = "🏭  NHÀ CUNG CẤP", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 100, 180), AutoSize = true, Location = new Point(20, 14) });

            var pnlTool = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, Padding = new Padding(14, 10, 14, 10) };
            var btnThem = MBtn("➕ Thêm", Color.FromArgb(0, 123, 94), new Point(14, 10));
            var btnSua  = MBtn("✏ Sửa",  Color.FromArgb(52, 120, 200), new Point(114, 10));
            var btnXoa  = MBtn("🗑 Xóa", Color.FromArgb(220, 53, 69),  new Point(214, 10));
            btnThem.Click += (s, e) => ShowDialog(null);
            btnSua.Click  += (s, e) => { if (dgv.CurrentRow != null) { var id = (int)dgv.CurrentRow.Cells["MaNCC"].Value; ShowDialog(_ds?.Find(x => x.MaNCC == id)); } };
            btnXoa.Click  += (s, e) => { if (dgv.CurrentRow != null) { int id = (int)dgv.CurrentRow.Cells["MaNCC"].Value; if (MessageBox.Show("Xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes && _dal.XoaMem(id)) LoadData(); } };
            pnlTool.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa });

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, BorderStyle = BorderStyle.None, RowHeadersVisible = false, BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240), Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 100, 180);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 28;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaNCC",       HeaderText = "Mã",          Width = 65 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNCC",      HeaderText = "Tên NCC",     FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaChi",      HeaderText = "Địa chỉ",     FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoDienThoai", HeaderText = "Số điện thoại",Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email",       HeaderText = "Email",        FillWeight = 20 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu",      HeaderText = "Ghi chú",      FillWeight = 15 });
            dgv.CellDoubleClick += (s, e) => { if (dgv.CurrentRow != null) { int id = (int)dgv.CurrentRow.Cells["MaNCC"].Value; ShowDialog(_ds?.Find(x => x.MaNCC == id)); } };

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 6, 14, 14) };
            pnlGrid.Controls.Add(dgv);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlTool);
            this.Controls.Add(pnlTitle);
        }

        private void LoadData()
        {
            _ds = _dal.GetAll(null);
            dgv.Rows.Clear();
            foreach (var n in _ds)
                dgv.Rows.Add(n.MaNCC, n.TenNCC, n.DiaChi, n.SoDienThoai, n.Email, n.GhiChu);
        }

        private void ShowDialog(NhaCungCap ncc)
        {
            var frm = new frmNhaCungCapChiTiet(ncc);
            if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private Button MBtn(string t, Color c, Point l)
        {
            var b = new Button { Text = t, Size = new Size(90, 30), Location = l, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }

    public class frmNhaCungCapChiTiet : Form
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();
        private NhaCungCap _ncc;
        private TextBox txtTen, txtDiaChi, txtSDT, txtEmail, txtGhiChu;

        public frmNhaCungCapChiTiet(NhaCungCap ncc)
        {
            _ncc = ncc;
            this.Text = ncc == null ? "Thêm nhà cung cấp" : "Sửa nhà cung cấp";
            this.Size = new Size(440, 320); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.BackColor = Color.White; this.Font = new Font("Segoe UI", 9.5f);

            int y = 16;
            AddRow("Tên NCC *",      out txtTen,    ref y, 290);
            AddRow("Địa chỉ",        out txtDiaChi, ref y, 290);
            AddRow("Số điện thoại",  out txtSDT,    ref y, 150);
            AddRow("Email",          out txtEmail,  ref y, 220);
            AddRow("Ghi chú",        out txtGhiChu, ref y, 290);

            var btnOK = new Button { Text = "✔ Lưu", DialogResult = DialogResult.OK, Size = new Size(100, 34), Location = new Point(200, y), BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOK.FlatAppearance.BorderSize = 0;
            var btnC = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Size = new Size(80, 34), Location = new Point(310, y) };
            btnOK.Click += (s, e) => Save();
            this.Controls.AddRange(new Control[] { btnOK, btnC });
            this.AcceptButton = btnOK; this.CancelButton = btnC;
            if (ncc != null) { txtTen.Text = ncc.TenNCC; txtDiaChi.Text = ncc.DiaChi; txtSDT.Text = ncc.SoDienThoai; txtEmail.Text = ncc.Email; txtGhiChu.Text = ncc.GhiChu; }
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text)) { MessageBox.Show("Vui lòng nhập tên NCC!"); this.DialogResult = DialogResult.None; return; }
            var n = _ncc ?? new NhaCungCap();
            n.TenNCC = txtTen.Text.Trim(); n.DiaChi = txtDiaChi.Text.Trim(); n.SoDienThoai = txtSDT.Text.Trim(); n.Email = txtEmail.Text.Trim(); n.GhiChu = txtGhiChu.Text.Trim();
            try { if (_ncc == null) _dal.Them(n); else _dal.Sua(n); }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); this.DialogResult = DialogResult.None; }
        }

        private void AddRow(string label, out TextBox txt, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = label + ":", AutoSize = true, Location = new Point(16, y + 3) });
            txt = new TextBox { Location = new Point(130, y), Width = w, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txt); y += 34;
        }
    }
}
