using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Forms
{
    public class ucQuanLyThuoc : UserControl
    {
        private readonly ThuocDAL    _thuocDAL = new ThuocDAL();
        private readonly DanhMucDAL  _dmDAL    = new DanhMucDAL();
        private readonly NhaCungCapDAL _nccDAL = new NhaCungCapDAL();

        private DataGridView dgvThuoc;
        private TextBox txtTimKiem;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private ComboBox cboDanhMuc;
        private List<Thuoc> _dsThuoc = new List<Thuoc>();

        public ucQuanLyThuoc()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // Title
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            var lblTitle = new Label { Text = "💊  QUẢN LÝ THUỐC", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 123, 94), AutoSize = true, Location = new Point(20, 14) };
            pnlTitle.Controls.Add(lblTitle);

            // Toolbar
            var pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White, Padding = new Padding(14, 10, 14, 10) };
            pnlToolbar.Controls.Add(new Label { Text = "Tìm kiếm:", AutoSize = true, Location = new Point(14, 18), Font = new Font("Segoe UI", 9.5f) });
            txtTimKiem = new TextBox { Location = new Point(85, 14), Width = 220, Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.FixedSingle, Text = "" };
            txtTimKiem.TextChanged += (s, e) => Filter();

            pnlToolbar.Controls.Add(new Label { Text = "Danh mục:", AutoSize = true, Location = new Point(320, 18), Font = new Font("Segoe UI", 9.5f) });
            cboDanhMuc = new ComboBox { Location = new Point(390, 14), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cboDanhMuc.SelectedIndexChanged += (s, e) => Filter();

            btnThem   = MakeBtn("➕ Thêm",  Color.FromArgb(0, 123, 94), new Point(610, 12));
            btnSua    = MakeBtn("✏ Sửa",   Color.FromArgb(52, 120, 200), new Point(710, 12));
            btnXoa    = MakeBtn("🗑 Xóa",  Color.FromArgb(220, 53, 69), new Point(810, 12));
            btnLamMoi = MakeBtn("🔄 Làm mới", Color.Gray, new Point(910, 12));

            btnThem.Click   += BtnThem_Click;
            btnSua.Click    += BtnSua_Click;
            btnXoa.Click    += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LoadData();

            pnlToolbar.Controls.AddRange(new Control[] { txtTimKiem, cboDanhMuc, btnThem, btnSua, btnXoa, btnLamMoi });

            // Grid
            dgvThuoc = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                BorderStyle = BorderStyle.None, RowHeadersVisible = false,
                BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240),
                Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvThuoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 94);
            dgvThuoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThuoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvThuoc.EnableHeadersVisualStyles = false;
            dgvThuoc.RowTemplate.Height = 28;
            dgvThuoc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 250);
            dgvThuoc.CellDoubleClick += (s, e) => BtnSua_Click(s, e);

            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaThuoc",    HeaderText = "Mã",           Width = 55,  FillWeight = 5 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",   HeaderText = "Tên thuốc",    FillWeight = 25 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDanhMuc", HeaderText = "Danh mục",     FillWeight = 15 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",      HeaderText = "ĐVT",          Width = 70,  FillWeight = 7 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaNhap",    HeaderText = "Giá nhập",     FillWeight = 12 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBan",     HeaderText = "Giá bán",      FillWeight = 12 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon", HeaderText = "Tồn kho",      FillWeight = 10 });
            dgvThuoc.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNCC",     HeaderText = "Nhà cung cấp", FillWeight = 14 });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 6, 14, 14) };
            pnlGrid.Controls.Add(dgvThuoc);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlToolbar);
            this.Controls.Add(pnlTitle);
        }

        private void LoadData()
        {
            _dsThuoc = _thuocDAL.GetAll(true);
            // Load danh mục filter
            var dsDM = _dmDAL.GetAll();
            cboDanhMuc.DataSource = null;
            var items = new List<DanhMucThuoc> { new DanhMucThuoc { MaDanhMuc = 0, TenDanhMuc = "-- Tất cả --" } };
            items.AddRange(dsDM);
            cboDanhMuc.DataSource    = items;
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember   = "MaDanhMuc";
            Filter();
        }

        private void Filter()
        {
            string kw = txtTimKiem.Text.Trim().ToLower();
            int maDM = cboDanhMuc.SelectedValue is int id ? id : 0;

            dgvThuoc.Rows.Clear();
            foreach (var t in _dsThuoc)
            {
                bool matchKw = string.IsNullOrEmpty(kw) || t.TenThuoc.ToLower().Contains(kw);
                bool matchDM = maDM == 0 || t.MaDanhMuc == maDM;
                if (!matchKw || !matchDM) continue;

                int ridx = dgvThuoc.Rows.Add(
                    t.MaThuoc, t.TenThuoc, t.TenDanhMuc, t.DonVi,
                    t.GiaNhap.ToString("N0"), t.GiaBan.ToString("N0"),
                    t.SoLuongTon, t.TenNCC);

                if (t.SoLuongTon <= 20)
                    dgvThuoc.Rows[ridx].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                if (t.SoLuongTon == 0)
                    dgvThuoc.Rows[ridx].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            var frm = new frmThuocChiTiet(null, _dmDAL.GetAll(), _nccDAL.GetAll());
            if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.CurrentRow == null) return;
            int id = (int)dgvThuoc.CurrentRow.Cells["MaThuoc"].Value;
            var t  = _thuocDAL.GetById(id);
            if (t == null) return;
            var frm = new frmThuocChiTiet(t, _dmDAL.GetAll(), _nccDAL.GetAll());
            if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThuoc.CurrentRow == null) return;
            int id = (int)dgvThuoc.CurrentRow.Cells["MaThuoc"].Value;
            string ten = dgvThuoc.CurrentRow.Cells["TenThuoc"].Value.ToString();
            if (MessageBox.Show($"Bạn có chắc muốn xóa thuốc:\n{ten}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (_thuocDAL.XoaMem(id))
                    { MessageBox.Show("Đã xóa!"); LoadData(); }
            }
        }

        private Button MakeBtn(string text, Color color, Point loc)
        {
            var btn = new Button { Text = text, Size = new Size(90, 30), Location = loc, Font = new Font("Segoe UI", 8.5f), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    // ---------------------------------------------------------------
    // Dialog thêm / sửa thuốc
    // ---------------------------------------------------------------
    public class frmThuocChiTiet : Form
    {
        private readonly ThuocDAL _dal = new ThuocDAL();
        private Thuoc _thuoc;

        private TextBox txtTen, txtDonVi, txtGiaNhap, txtGiaBan, txtMoTa;
        private ComboBox cboDanhMuc, cboNCC;

        public frmThuocChiTiet(Thuoc thuoc, List<DanhMucThuoc> dsDM, List<NhaCungCap> dsNCC)
        {
            _thuoc = thuoc;
            this.Text = thuoc == null ? "Thêm thuốc mới" : "Sửa thông tin thuốc";
            this.Size = new Size(480, 420); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f); this.BackColor = Color.White;

            int y = 18;
            AddRow("Tên thuốc *",     out txtTen,     20, ref y, 400);
            AddRow("Đơn vị tính *",   out txtDonVi,   20, ref y, 150);
            AddRow("Giá nhập (₫)",    out txtGiaNhap, 20, ref y, 150);
            AddRow("Giá bán (₫)",     out txtGiaBan,  20, ref y, 150);

            AddLabel("Danh mục:", 20, y);
            cboDanhMuc = new ComboBox { Location = new Point(130, y), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
            cboDanhMuc.DataSource = dsDM; cboDanhMuc.DisplayMember = "TenDanhMuc"; cboDanhMuc.ValueMember = "MaDanhMuc";
            this.Controls.Add(cboDanhMuc); y += 36;

            AddLabel("Nhà cung cấp:", 20, y);
            cboNCC = new ComboBox { Location = new Point(130, y), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
            cboNCC.DataSource = dsNCC; cboNCC.DisplayMember = "TenNCC"; cboNCC.ValueMember = "MaNCC";
            this.Controls.Add(cboNCC); y += 36;

            AddLabel("Mô tả:", 20, y);
            txtMoTa = new TextBox { Location = new Point(130, y), Width = 290, Height = 52, Multiline = true, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtMoTa); y += 64;

            var btnOK = new Button { Text = "✔ Lưu", DialogResult = DialogResult.OK, Size = new Size(100, 34), Location = new Point(200, y), BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOK.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Size = new Size(80, 34), Location = new Point(310, y) };
            btnOK.Click += BtnOK_Click;
            this.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.AcceptButton = btnOK; this.CancelButton = btnCancel;

            if (thuoc != null) FillForm();
        }

        private void FillForm()
        {
            txtTen.Text    = _thuoc.TenThuoc;
            txtDonVi.Text  = _thuoc.DonVi;
            txtGiaNhap.Text = _thuoc.GiaNhap.ToString("N0");
            txtGiaBan.Text  = _thuoc.GiaBan.ToString("N0");
            txtMoTa.Text   = _thuoc.MoTa;
            if (_thuoc.MaDanhMuc.HasValue) cboDanhMuc.SelectedValue = _thuoc.MaDanhMuc.Value;
            if (_thuoc.MaNCC.HasValue)     cboNCC.SelectedValue = _thuoc.MaNCC.Value;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text) || string.IsNullOrWhiteSpace(txtDonVi.Text))
            { MessageBox.Show("Vui lòng nhập đầy đủ tên thuốc và đơn vị!", "Lỗi"); this.DialogResult = DialogResult.None; return; }

            decimal gn = 0, gb = 0;
            decimal.TryParse(txtGiaNhap.Text.Replace(",",""), out gn);
            decimal.TryParse(txtGiaBan.Text.Replace(",",""),  out gb);

            var t = _thuoc ?? new Thuoc();
            t.TenThuoc  = txtTen.Text.Trim();
            t.DonVi     = txtDonVi.Text.Trim();
            t.GiaNhap   = gn;
            t.GiaBan    = gb;
            t.MoTa      = txtMoTa.Text.Trim();
            t.MaDanhMuc = cboDanhMuc.SelectedValue as int?;
            t.MaNCC     = cboNCC.SelectedValue as int?;

            try
            {
                if (_thuoc == null) _dal.Them(t);
                else                _dal.Sua(t);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); this.DialogResult = DialogResult.None; }
        }

        private void AddRow(string label, out TextBox txt, int x, ref int y, int w)
        {
            AddLabel(label, x, y);
            txt = new TextBox { Location = new Point(x + 110, y), Width = w, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f) };
            this.Controls.Add(txt);
            y += 36;
        }
        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y + 3), ForeColor = Color.FromArgb(60, 60, 60) });
        }
    }
}
