using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.DAL
{
    public class BaoCaoDAL
    {
        public List<ThongKeDoanhThu> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            var list = new List<ThongKeDoanhThu>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT
                        DATE(hd.NgayBan) AS Ngay,
                        COUNT(hd.MaHoaDon) AS SoHoaDon,
                        SUM(hd.ThanhToan) AS DoanhThu
                    FROM HoaDon hd
                    WHERE DATE(hd.NgayBan) BETWEEN @tn AND @dn
                    GROUP BY DATE(hd.NgayBan)
                    ORDER BY Ngay";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn", tuNgay.Date);
                    cmd.Parameters.AddWithValue("@dn", denNgay.Date);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read())
                            list.Add(new ThongKeDoanhThu
                            {
                                Ngay     = rdr.GetDateTime("Ngay"),
                                SoHoaDon = rdr.GetInt32("SoHoaDon"),
                                DoanhThu = rdr.GetDecimal("DoanhThu"),
                                LoiNhuan = 0
                            });
                }
            }
            return list;
        }

        public List<ThongKeThuocBanChay> GetThuocBanChay(DateTime tuNgay, DateTime denNgay, int topN = 10)
        {
            var list = new List<ThongKeThuocBanChay>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT t.MaThuoc, t.TenThuoc, t.DonVi,
                           SUM(ct.SoLuong) AS TongSoLuong,
                           SUM(ct.ThanhTien) AS TongDoanhThu
                    FROM ChiTietHoaDon ct
                    JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon
                    JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                    WHERE DATE(hd.NgayBan) BETWEEN @tn AND @dn
                    GROUP BY t.MaThuoc, t.TenThuoc, t.DonVi
                    ORDER BY TongSoLuong DESC
                    LIMIT @topN";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn",   tuNgay.Date);
                    cmd.Parameters.AddWithValue("@dn",   denNgay.Date);
                    cmd.Parameters.AddWithValue("@topN", topN);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read())
                            list.Add(new ThongKeThuocBanChay
                            {
                                MaThuoc      = rdr.GetInt32("MaThuoc"),
                                TenThuoc     = rdr.GetString("TenThuoc"),
                                DonVi        = rdr.GetString("DonVi"),
                                TongSoLuong  = rdr.GetInt32("TongSoLuong"),
                                TongDoanhThu = rdr.GetDecimal("TongDoanhThu")
                            });
                }
            }
            return list;
        }

        public (decimal TongDoanhThu, int TongHoaDon, decimal LoiNhuan) GetTongKetHomNay()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT COUNT(*) AS SoHD, COALESCE(SUM(ThanhToan),0) AS DoanhThu
                    FROM HoaDon WHERE DATE(NgayBan) = CURDATE()";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                        return (rdr.GetDecimal("DoanhThu"), rdr.GetInt32("SoHD"), 0);
                }
            }
            return (0, 0, 0);
        }

        public (decimal TongDoanhThu, int TongHoaDon) GetTongKetThang(int thang, int nam)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT COUNT(*) AS SoHD, COALESCE(SUM(ThanhToan),0) AS DoanhThu
                               FROM HoaDon
                               WHERE MONTH(NgayBan)=@thang AND YEAR(NgayBan)=@nam";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@thang", thang);
                    cmd.Parameters.AddWithValue("@nam",   nam);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                            return (rdr.GetDecimal("DoanhThu"), rdr.GetInt32("SoHD"));
                    }
                }
            }
            return (0, 0);
        }
    }
}
