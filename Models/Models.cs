using System;

namespace QuanLyNhaThuoc.Models
{
    public class NguoiDung
    {
        public int MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
        public bool IsAdmin => VaiTro == "Admin";
    }

    public class DanhMucThuoc
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public string MoTa { get; set; }
        public override string ToString() => TenDanhMuc;
    }

    public class NhaCungCap
    {
        public int MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string GhiChu { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
        public override string ToString() => TenNCC;
    }

    public class Thuoc
    {
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public int? MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public int? MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DonVi { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string MoTa { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
        public override string ToString() => TenThuoc;
    }

    public class LoThuoc
    {
        public int MaLo { get; set; }
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string SoLoSX { get; set; }
        public DateTime? NgaySX { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int SoLuongNhap { get; set; }
        public int SoLuongTon { get; set; }
        public decimal GiaNhap { get; set; }
        public DateTime NgayNhap { get; set; }

        public bool SapHetHan => (NgayHetHan - DateTime.Today).TotalDays <= 90;
        public bool DaHetHan  => NgayHetHan < DateTime.Today;
        public int SoNgayConLai => (int)(NgayHetHan - DateTime.Today).TotalDays;
    }

    public class PhieuNhap
    {
        public int MaPhieuNhap { get; set; }
        public int? MaNCC { get; set; }
        public string TenNCC { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }
        public string NguoiNhap { get; set; }
    }

    public class ChiTietPhieuNhap
    {
        public int MaCTPN { get; set; }
        public int MaPhieuNhap { get; set; }
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonVi { get; set; }
        public int? MaLo { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string SoLo { get; set; }
    }

    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public DateTime NgayBan { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhToan { get; set; }
        public string GhiChu { get; set; }
        public string NguoiBan { get; set; }
    }

    public class ChiTietHoaDon
    {
        public int MaCTHD { get; set; }
        public int MaHoaDon { get; set; }
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonVi { get; set; }
        public int? MaLo { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    // ViewModel cho báo cáo
    public class ThongKeDoanhThu
    {
        public DateTime Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal LoiNhuan { get; set; }
    }

    public class ThongKeThuocBanChay
    {
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonVi { get; set; }
        public int TongSoLuong { get; set; }
        public decimal TongDoanhThu { get; set; }
    }
}
