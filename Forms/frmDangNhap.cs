using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;

namespace QuanLyNhaThuoc.Forms
{
    public class frmDangNhap : Form
    {
        private Panel pnlLeft;
        private Panel pnlRight;
        private Label lblAppName;
        private Label lblSubtitle;
        private Label lblVersion;
        private Label lblTitle;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Label lblStatus;
        private CheckBox chkShowPass;

        private readonly NguoiDungDAL _dal = new NguoiDungDAL();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text            = "Đăng Nhập - Quản Lý Nhà Thuốc";
            this.Size            = new Size(820, 520);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9.5f);

            // ====== LEFT PANEL (branding) ======
            pnlLeft = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 340,
                BackColor = Color.FromArgb(0, 123, 94)
            };

            lblAppName = new Label
            {
                Text      = "💊 NHÀ THUỐC",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                AutoSize  = false,
                Width     = 300,
                Height    = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                Location  = new Point(20, 150)
            };

            lblSubtitle = new Label
            {
                Text      = "AN KHANG",
                ForeColor = Color.FromArgb(180, 255, 220),
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize  = false,
                Width     = 300,
                Height    = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Location  = new Point(20, 205)
            };

            var lblDesc = new Label
            {
                Text      = "Phần mềm quản lý nhà thuốc\ntư nhân chuyên nghiệp",
                ForeColor = Color.FromArgb(200, 255, 230),
                Font      = new Font("Segoe UI", 10f),
                AutoSize  = false,
                Width     = 300,
                Height    = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                Location  = new Point(20, 255)
            };

            lblVersion = new Label
            {
                Text      = "v1.0.0 © 2024",
                ForeColor = Color.FromArgb(150, 220, 180),
                Font      = new Font("Segoe UI", 8f),
                AutoSize  = false,
                Width     = 300,
                Height    = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Location  = new Point(20, 430)
            };

            pnlLeft.Controls.AddRange(new Control[] { lblAppName, lblSubtitle, lblDesc, lblVersion });

            // ====== RIGHT PANEL (login form) ======
            // NOTE: No Padding — use explicit Location for all controls
            pnlRight = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text      = "Đăng nhập hệ thống",
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize  = false,
                Width     = 350,
                Height    = 45,
                Location  = new Point(50, 60)
            };

            var lblWelcome = new Label
            {
                Text      = "Vui lòng nhập thông tin đăng nhập",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
                AutoSize  = false,
                Width     = 350,
                Height    = 25,
                Location  = new Point(50, 108)
            };

            lblTenDangNhap = new Label
            {
                Text     = "Tên đăng nhập",
                Font     = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(50, 150)
            };

            txtTenDangNhap = new TextBox
            {
                Location    = new Point(50, 173),
                Size        = new Size(330, 32),
                Font        = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                Text        = "admin"
            };

            lblMatKhau = new Label
            {
                Text     = "Mật khẩu",
                Font     = new Font("Segoe UI", 9.5f),
                AutoSize = true,
                Location = new Point(50, 220)
            };

            txtMatKhau = new TextBox
            {
                Location     = new Point(50, 243),
                Size         = new Size(330, 32),
                Font         = new Font("Segoe UI", 10.5f),
                BorderStyle  = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text         = "admin123"
            };

            chkShowPass = new CheckBox
            {
                Text      = "Hiển thị mật khẩu",
                Location  = new Point(50, 285),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray
            };
            chkShowPass.CheckedChanged += (s, e) =>
                txtMatKhau.PasswordChar = chkShowPass.Checked ? '\0' : '●';

            btnDangNhap = new Button
            {
                Text      = "ĐĂNG NHẬP",
                Location  = new Point(50, 320),
                Size      = new Size(330, 44),
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 123, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.Click += BtnDangNhap_Click;

            lblStatus = new Label
            {
                Text      = "",
                ForeColor = Color.Crimson,
                Font      = new Font("Segoe UI", 9f),
                AutoSize  = false,
                Width     = 330,
                Height    = 30,
                Location  = new Point(50, 372),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlRight.Controls.AddRange(new Control[]
            {
                lblTitle, lblWelcome,
                lblTenDangNhap, txtTenDangNhap,
                lblMatKhau, txtMatKhau,
                chkShowPass, btnDangNhap, lblStatus
            });

            // IMPORTANT: Add pnlRight (Fill) BEFORE pnlLeft (Left)
            // so docking resolves correctly
            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);

            this.AcceptButton = btnDangNhap;
            txtMatKhau.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnDangNhap_Click(s, e); };
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                lblStatus.Text = "⚠ Vui lòng nhập đầy đủ thông tin!";
                return;
            }

            btnDangNhap.Enabled = false;
            btnDangNhap.Text    = "Đang đăng nhập...";

            try
            {
                var user = _dal.DangNhap(txtTenDangNhap.Text.Trim(), txtMatKhau.Text);
                if (user != null)
                {
                    Session.CurrentUser = user;
                    this.DialogResult   = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblStatus.Text = "✗ Tên đăng nhập hoặc mật khẩu không đúng!";
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Lỗi kết nối CSDL: " + ex.Message;
            }
            finally
            {
                btnDangNhap.Enabled = true;
                btnDangNhap.Text    = "ĐĂNG NHẬP";
            }
        }
    }
}
