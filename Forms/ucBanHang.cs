using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.Forms
{
    public class ucBanHang : UserControl
    {
        private readonly ThuocDAL  _thuocDAL = new ThuocDAL();
        private readonly HoaDonDAL _hdDAL    = new HoaDonDAL();

        private TextBox txtTimThuoc, txtTenKhach, txtSoDT, txtGhiChu, txtGiamGia;
        private DataGridView dgvTimKiem, dgvGioHang;
        private Label lblTongTien, lblThanhToan;
        private Button btnThanhToan, btnXoaHD;
        private NumericUpDown numSoLuong;

        private List<ChiTietHoaDon> _gioHang = new List<ChiTietHoaDon>();

        public ucBanHang()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock = DockStyle.Fill;
            BuildUI();
        }

        private void BuildUI()
        {
            // Title bar
            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };
            var lblTitle = new Label
            {
                Text = "🛒  BÁN THUỐC",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 94),
                AutoSize = true, Location = new Point(20, 14)
            };
            pnlTitle.Controls.Add(lblTitle);

            // Main layout: Left (search) | Right (cart)
            var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 12, 8) };

            // ---- LEFT: Search panel ----
            var pnlLeft = new Panel
            {
                Width = 460, Dock = DockStyle.Left,
                BackColor = Color.Transparent, Padding = new Padding(0, 0, 8, 0)
            };

            var pnlSearch = new Panel
            {
                Dock = DockStyle.Top, Height = 50, BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            txtTimThuoc = new TextBox
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "🔍 Tìm thuốc theo tên..."
            };
            txtTimThuoc.TextChanged += TxtTimThuoc_Changed;
            pnlSearch.Controls.Add(txtTimThuoc);

            dgvTimKiem = CreateDGV();
            dgvTimKiem.Dock = DockStyle.Fill;
            dgvTimKiem.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaThuoc",   HeaderText = "Mã",         Width = 55 });
            dgvTimKiem.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc",  HeaderText = "Tên thuốc",  Width = 180 });
            dgvTimKiem.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",     HeaderText = "ĐVT",        Width = 60 });
            dgvTimKiem.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaBan",    HeaderText = "Giá bán",    Width = 90 });
            dgvTimKiem.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuongTon",HeaderText = "Tồn",        Width = 55 });
            dgvTimKiem.CellDoubleClick += DgvTimKiem_DoubleClick;

            var pnlAddRow = new Panel
            {
                Dock = DockStyle.Bottom, Height = 50, BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            var lblSL = new Label { Text = "Số lượng:", AutoSize = true, Location = new Point(10, 16) };
            numSoLuong = new NumericUpDown
            {
                Minimum = 1, Maximum = 9999, Value = 1,
                Location = new Point(75, 12), Width = 70,
                Font = new Font("Segoe UI", 10f)
            };
            var btnThem = new Button
            {
                Text = "➕ Thêm vào giỏ", Location = new Point(155, 10),
                Size = new Size(140, 30), Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Click += BtnThem_Click;
            pnlAddRow.Controls.AddRange(new Control[] { lblSL, numSoLuong, btnThem });

            pnlLeft.Controls.Add(dgvTimKiem);
            pnlLeft.Controls.Add(pnlAddRow);
            pnlLeft.Controls.Add(pnlSearch);

            // ---- RIGHT: Cart panel ----
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var pnlKhach = new Panel
            {
                Dock = DockStyle.Top, Height = 110, BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 8)
            };
            AddLabel(pnlKhach, "Tên khách hàng:", 10, 10);
            txtTenKhach = AddTextBox(pnlKhach, 10, 30, 180);
            AddLabel(pnlKhach, "Số điện thoại:", 205, 10);
            txtSoDT = AddTextBox(pnlKhach, 205, 30, 150);
            AddLabel(pnlKhach, "Ghi chú:", 370, 10);
            txtGhiChu = AddTextBox(pnlKhach, 370, 30, 150);

            dgvGioHang = CreateDGV();
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenThuoc", HeaderText = "Tên thuốc", Width = 180 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi",    HeaderText = "ĐVT",       Width = 55 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong",  HeaderText = "SL",        Width = 55 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonGia",   HeaderText = "Đơn giá",   Width = 90 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien",HeaderText = "Thành tiền",Width = 110 });

            var btnXoaDong = new DataGridViewButtonColumn { HeaderText = "Xóa", Text = "✕", UseColumnTextForButtonValue = true, Width = 40 };
            dgvGioHang.Columns.Add(btnXoaDong);
            dgvGioHang.CellClick += DgvGioHang_CellClick;

            var pnlThanhtoan = new Panel
            {
                Dock = DockStyle.Bottom, Height = 130, BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            AddLabel(pnlThanhtoan, "Giảm giá (₫):", 10, 8);
            txtGiamGia = AddTextBox(pnlThanhtoan, 10, 30, 120);
            txtGiamGia.Text = "0";
            txtGiamGia.TextChanged += (s, e) => TinhTong();

            lblTongTien = new Label
            {
                Text = "Tổng tiền: 0 ₫",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 50),
                AutoSize = true, Location = new Point(150, 12)
            };
            lblThanhToan = new Label
            {
                Text = "Thanh toán: 0 ₫",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 94),
                AutoSize = true, Location = new Point(150, 38)
            };

            btnThanhToan = new Button
            {
                Text = "✔ THANH TOÁN", Size = new Size(155, 44),
                Location = new Point(14, 76),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 123, 94), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += BtnThanhToan_Click;

            btnXoaHD = new Button
            {
                Text = "🗑 Hủy HD", Size = new Size(100, 44),
                Location = new Point(178, 76),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnXoaHD.FlatAppearance.BorderSize = 0;
            btnXoaHD.Click += (s, e) => XoaGioHang();

            pnlThanhtoan.Controls.AddRange(new Control[]
                { lblTongTien, lblThanhToan, btnThanhToan, btnXoaHD,
                  AddLabel(pnlThanhtoan, "Giảm giá (₫):", 10, 8), txtGiamGia });

            pnlRight.Controls.Add(dgvGioHang);
            pnlRight.Controls.Add(pnlThanhtoan);
            pnlRight.Controls.Add(pnlKhach);

            pnlBody.Controls.Add(pnlRight);
            pnlBody.Controls.Add(pnlLeft);

            this.Controls.Add(pnlBody);
            this.Controls.Add(pnlTitle);

            LoadAllThuoc();
        }

        private void LoadAllThuoc()
        {
            var list = _thuocDAL.GetAll(true);
            dgvTimKiem.Rows.Clear();
            foreach (var t in list)
                dgvTimKiem.Rows.Add(t.MaThuoc, t.TenThuoc, t.DonVi, t.GiaBan.ToString("N0"), t.SoLuongTon);
        }

        private void TxtTimThuoc_Changed(object sender, EventArgs e)
        {
            string kw = txtTimThuoc.Text.Trim();
            var list = string.IsNullOrEmpty(kw) ? _thuocDAL.GetAll(true) : _thuocDAL.TimKiem(kw);
            dgvTimKiem.Rows.Clear();
            foreach (var t in list)
                dgvTimKiem.Rows.Add(t.MaThuoc, t.TenThuoc, t.DonVi, t.GiaBan.ToString("N0"), t.SoLuongTon);
        }

        private void DgvTimKiem_DoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ThemVaoGio();
        }

        private void BtnThem_Click(object sender, EventArgs e) => ThemVaoGio();

        private void ThemVaoGio()
        {
            if (dgvTimKiem.CurrentRow == null) return;
            var row = dgvTimKiem.CurrentRow;
            int maThuoc  = (int)row.Cells["MaThuoc"].Value;
            string tenThuoc = row.Cells["TenThuoc"].Value.ToString();
            string donVi    = row.Cells["DonVi"].Value.ToString();
            decimal giaBan  = decimal.Parse(row.Cells["GiaBan"].Value.ToString().Replace(",","").Replace(".",""));
            int ton = int.Parse(row.Cells["SoLuongTon"].Value.ToString());
            int sl  = (int)numSoLuong.Value;

            if (sl > ton) { MessageBox.Show($"Không đủ tồn kho! Còn {ton} {donVi}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var existing = _gioHang.Find(x => x.MaThuoc == maThuoc);
            if (existing != null)
            {
                existing.SoLuong  += sl;
                existing.ThanhTien = existing.SoLuong * existing.DonGia;
            }
            else
            {
                _gioHang.Add(new ChiTietHoaDon
                {
                    MaThuoc = maThuoc, TenThuoc = tenThuoc, DonVi = donVi,
                    SoLuong = sl, DonGia = giaBan, ThanhTien = sl * giaBan
                });
            }
            RefreshGioHang();
        }

        private void DgvGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvGioHang.Columns.Count - 1) return;
            _gioHang.RemoveAt(e.RowIndex);
            RefreshGioHang();
        }

        private void RefreshGioHang()
        {
            dgvGioHang.Rows.Clear();
            foreach (var ct in _gioHang)
                dgvGioHang.Rows.Add(ct.TenThuoc, ct.DonVi, ct.SoLuong,
                    ct.DonGia.ToString("N0"), ct.ThanhTien.ToString("N0"));
            TinhTong();
        }

        private void TinhTong()
        {
            decimal tong = 0;
            foreach (var ct in _gioHang) tong += ct.ThanhTien;
            decimal giamGia = 0;
            decimal.TryParse(txtGiamGia.Text.Replace(",",""), out giamGia);
            decimal thanh = tong - giamGia;
            if (thanh < 0) thanh = 0;
            lblTongTien.Text   = $"Tổng tiền: {tong:N0} ₫";
            lblThanhToan.Text  = $"Thanh toán: {thanh:N0} ₫";
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0) { MessageBox.Show("Giỏ hàng trống!", "Thông báo"); return; }
            decimal tong = 0;
            foreach (var ct in _gioHang) tong += ct.ThanhTien;
            decimal giamGia = 0;
            decimal.TryParse(txtGiamGia.Text.Replace(",",""), out giamGia);

            var hd = new HoaDon
            {
                NgayBan     = DateTime.Now,
                TenKhach    = txtTenKhach.Text.Trim(),
                SoDienThoai = txtSoDT.Text.Trim(),
                TongTien    = tong,
                GiamGia     = giamGia,
                ThanhToan   = tong - giamGia,
                GhiChu      = txtGhiChu.Text.Trim(),
                NguoiBan    = Session.CurrentUser?.HoTen
            };
            try
            {
                int maHD = _hdDAL.TaoHoaDon(hd, _gioHang);
                MessageBox.Show($"✔ Thanh toán thành công!\nMã HD: {maHD}\nThành tiền: {hd.ThanhToan:N0} ₫",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaGioHang()
        {
            _gioHang.Clear();
            dgvGioHang.Rows.Clear();
            txtTenKhach.Clear(); txtSoDT.Clear(); txtGhiChu.Clear();
            txtGiamGia.Text = "0";
            TinhTong();
        }

        // Helpers
        private DataGridView CreateDGV()
        {
            var dgv = new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false,
                BorderStyle = BorderStyle.None, RowHeadersVisible = false,
                BackgroundColor = Color.White, GridColor = Color.FromArgb(230, 235, 240),
                Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 28;
            return dgv;
        }

        private Label AddLabel(Control parent, string text, int x, int y)
        {
            var lbl = new Label { Text = text, AutoSize = true, Location = new Point(x, y), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8.5f) };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(Control parent, int x, int y, int w)
        {
            var txt = new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(txt);
            return txt;
        }
    }
}
