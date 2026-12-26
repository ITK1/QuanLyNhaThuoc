using System;
using System.Windows.Forms;
using QuanLyNhaThuoc.DAL;
using QuanLyNhaThuoc.Forms;

namespace QuanLyNhaThuoc
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Kiểm tra kết nối CSDL
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "Không thể kết nối tới cơ sở dữ liệu MySQL!\n\n" +
                    "Vui lòng kiểm tra:\n" +
                    "• MySQL Server đang chạy\n" +
                    "• Cấu hình kết nối trong App.config\n" +
                    "• Database 'QuanLyNhaThuoc' đã được tạo",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            var loginForm = new frmDangNhap();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new frmMain());
            }
        }
    }
}
