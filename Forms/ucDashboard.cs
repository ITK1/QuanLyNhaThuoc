using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.Forms
{
    public class ucDashboard : UserControl
    {
        private readonly BaoCaoDAL  _baoCaoDAL = new BaoCaoDAL();
        private readonly ThuocDAL   _thuocDAL  = new ThuocDAL();
        private readonly LoThuocDAL _loDAL     = new LoThuocDAL();

        // Callbacks set by frmMain to allow navigation from dashboard buttons
        public Action OnNavigateBanHang    { get; set; }
        public Action OnNavigateNhapHang   { get; set; }
        public Action OnNavigateKiemKho    { get; set; }
        public Action OnNavigateBaoCao     { get; set; }

        public ucDashboard()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Dock      = DockStyle.Fill;
            BuildUI();
        }

        private void BuildUI()
        {
            // Title
            var lblTitle = new Label
            {
                Text      = "TỔNG QUAN HỆ THỐNG",
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 60),
                AutoSize  = true,
                Location  = new Point(24, 24)
            };

            var lblDate = new Label
            {
                Text      = "Ngày " + DateTime.Now.ToString("dd/MM/yyyy"),
                Font      = new Font("Segoe UI", 10f),
                ForeColor = Color.Gray,
                AutoSize  = true,
                Location  = new Point(24, 55)
            };

            // Stat Cards row
            var (doanhThu, soHD, _) = _baoCaoDAL.GetTongKetHomNay();
            var thuocSapHet    = _thuocDAL.GetThuocSapHetHang(20);
            var loSapHetHan    = _loDAL.GetSapHetHan(90);

            var card1 = MakeCard("Doanh Thu Hôm Nay", doanhThu.ToString("N0") + " ₫", "💰", Color.FromArgb(0, 150, 110));
            var card2 = MakeCard("Hóa Đơn Hôm Nay",  soHD.ToString(),               "🧾", Color.FromArgb(52, 120, 200));
            var card3 = MakeCard("Thuốc Sắp Hết Hàng", thuocSapHet.Count.ToString(), "⚠",  Color.FromArgb(220, 130, 0));
            var card4 = MakeCard("Lô Sắp Hết Hạn",    loSapHetHan.Count.ToString(),  "⏰", Color.FromArgb(200, 60, 60));

            card1.Location = new Point(24,  90);
            card2.Location = new Point(234, 90);
            card3.Location = new Point(444, 90);
            card4.Location = new Point(654, 90);

            // Quick action buttons
            var lblQuick = new Label
            {
                Text = "THAO TÁC NHANH",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 80),
                AutoSize = true,
                Location = new Point(24, 240)
            };

            var btnBanNhanh  = MakeQuickBtn("🛒 Bán Thuốc Ngay", Color.FromArgb(0, 150, 110),  new Point(24,  270));
            var btnNhapNhanh = MakeQuickBtn("📦 Tạo Phiếu Nhập", Color.FromArgb(52, 120, 200), new Point(194, 270));
            var btnKiemKho   = MakeQuickBtn("📋 Kiểm Kho",        Color.FromArgb(120, 80, 180), new Point(364, 270));
            var btnBaoCao    = MakeQuickBtn("📊 Xem Báo Cáo",     Color.FromArgb(180, 100, 0),  new Point(534, 270));

            btnBanNhanh.Click  += (s, e) => OnNavigateBanHang?.Invoke();
            btnNhapNhanh.Click += (s, e) => OnNavigateNhapHang?.Invoke();
            btnKiemKho.Click   += (s, e) => OnNavigateKiemKho?.Invoke();
            btnBaoCao.Click    += (s, e) => OnNavigateBaoCao?.Invoke();

            // Warnings section
            var lblWarn = new Label
            {
                Text = "CẢNH BÁO",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 60, 60),
                AutoSize = true,
                Location = new Point(24, 360)
            };

            var dgvWarn = new DataGridView
            {
                Location            = new Point(24, 390),
                Size                = new Size(860, 200),
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false,
                BackgroundColor     = Color.White,
                GridColor           = Color.FromArgb(230, 235, 240),
                Font                = new Font("Segoe UI", 9f),
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvWarn.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
            dgvWarn.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvWarn.EnableHeadersVisualStyles = false;
            dgvWarn.Columns.Add("Loai",    "Loại cảnh báo");
            dgvWarn.Columns.Add("TenThuoc","Tên thuốc");
            dgvWarn.Columns.Add("ChiTiet", "Chi tiết");

            foreach (var t in thuocSapHet)
                dgvWarn.Rows.Add("⚠ Sắp hết hàng", t.TenThuoc, $"Còn {t.SoLuongTon} {t.DonVi}");

            foreach (var lo in loSapHetHan)
                dgvWarn.Rows.Add("⏰ Sắp hết hạn", lo.TenThuoc,
                    lo.DaHetHan
                        ? $"ĐÃ HẾT HẠN - Lô: {lo.SoLoSX}"
                        : $"Còn {lo.SoNgayConLai} ngày - Lô: {lo.SoLoSX} - HH: {lo.NgayHetHan:dd/MM/yyyy}");

            // Color rows
            for (int i = 0; i < dgvWarn.Rows.Count; i++)
            {
                var loai = dgvWarn.Rows[i].Cells["Loai"].Value?.ToString() ?? "";
                if (loai.Contains("hết hàng"))
                    dgvWarn.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                else if (loai.Contains("hết hạn"))
                    dgvWarn.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
            }

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblDate,
                card1, card2, card3, card4,
                lblQuick, btnBanNhanh, btnNhapNhanh, btnKiemKho, btnBaoCao,
                lblWarn, dgvWarn
            });
        }

        private Panel MakeCard(string title, string value, string icon, Color color)
        {
            var card = new Panel
            {
                Size      = new Size(200, 130),
                BackColor = Color.White
            };
            // Left color bar
            var bar = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = color };
            var lblIcon = new Label
            {
                Text = icon, Font = new Font("Segoe UI", 22f),
                AutoSize = true, Location = new Point(20, 18)
            };
            var lblVal = new Label
            {
                Text = value, Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = color, AutoSize = true, Location = new Point(14, 58)
            };
            var lblTitle2 = new Label
            {
                Text = title, Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Gray, AutoSize = false,
                Width = 175, Height = 30, Location = new Point(14, 92),
                TextAlign = ContentAlignment.TopLeft
            };
            card.Controls.AddRange(new Control[] { bar, lblIcon, lblVal, lblTitle2 });
            return card;
        }

        private Button MakeQuickBtn(string text, Color color, Point location)
        {
            var btn = new Button
            {
                Text      = text,
                Size      = new Size(160, 52),
                Location  = location,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
