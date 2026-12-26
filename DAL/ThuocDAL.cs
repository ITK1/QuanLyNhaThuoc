using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.DAL
{
    public class ThuocDAL
    {
        private const string BASE_SELECT = @"
            SELECT t.*, dm.TenDanhMuc, ncc.TenNCC
            FROM Thuoc t
            LEFT JOIN DanhMucThuoc dm ON t.MaDanhMuc = dm.MaDanhMuc
            LEFT JOIN NhaCungCap ncc ON t.MaNCC = ncc.MaNCC";

        public List<Thuoc> GetAll(bool? isActive = true)
        {
            var list = new List<Thuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = BASE_SELECT + (isActive.HasValue ? " WHERE t.IsActive=@ia" : "") + " ORDER BY t.TenThuoc";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (isActive.HasValue) cmd.Parameters.AddWithValue("@ia", isActive.Value ? 1 : 0);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapThuoc(rdr));
                }
            }
            return list;
        }

        public List<Thuoc> TimKiem(string keyword)
        {
            var list = new List<Thuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = BASE_SELECT + " WHERE t.IsActive=1 AND t.TenThuoc LIKE @kw ORDER BY t.TenThuoc";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapThuoc(rdr));
                }
            }
            return list;
        }

        public Thuoc GetById(int maThuoc)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = BASE_SELECT + " WHERE t.MaThuoc=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", maThuoc);
                    using (var rdr = cmd.ExecuteReader())
                        if (rdr.Read()) return MapThuoc(rdr);
                }
            }
            return null;
        }

        public List<Thuoc> GetThuocSapHetHang(int nguong = 20)
        {
            var list = new List<Thuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = BASE_SELECT + " WHERE t.IsActive=1 AND t.SoLuongTon <= @ng ORDER BY t.SoLuongTon";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ng", nguong);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapThuoc(rdr));
                }
            }
            return list;
        }

        public int Them(Thuoc t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Thuoc(TenThuoc,MaDanhMuc,MaNCC,DonVi,GiaNhap,GiaBan,SoLuongTon,MoTa,IsActive)
                               VALUES(@tn,@dm,@ncc,@dv,@gn,@gb,@sl,@mt,1);
                               SELECT LAST_INSERT_ID();";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn",  t.TenThuoc);
                    cmd.Parameters.AddWithValue("@dm",  (object)t.MaDanhMuc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", (object)t.MaNCC ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dv",  t.DonVi);
                    cmd.Parameters.AddWithValue("@gn",  t.GiaNhap);
                    cmd.Parameters.AddWithValue("@gb",  t.GiaBan);
                    cmd.Parameters.AddWithValue("@sl",  t.SoLuongTon);
                    cmd.Parameters.AddWithValue("@mt",  (object)t.MoTa ?? DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Sua(Thuoc t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE Thuoc SET TenThuoc=@tn,MaDanhMuc=@dm,MaNCC=@ncc,DonVi=@dv,
                               GiaNhap=@gn,GiaBan=@gb,MoTa=@mt WHERE MaThuoc=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn",  t.TenThuoc);
                    cmd.Parameters.AddWithValue("@dm",  (object)t.MaDanhMuc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ncc", (object)t.MaNCC ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dv",  t.DonVi);
                    cmd.Parameters.AddWithValue("@gn",  t.GiaNhap);
                    cmd.Parameters.AddWithValue("@gb",  t.GiaBan);
                    cmd.Parameters.AddWithValue("@mt",  (object)t.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id",  t.MaThuoc);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaMem(int maThuoc)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("UPDATE Thuoc SET IsActive=0 WHERE MaThuoc=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", maThuoc);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CapNhatSoLuong(int maThuoc, int delta, MySqlConnection conn, MySqlTransaction tran)
        {
            using (var cmd = new MySqlCommand(
                "UPDATE Thuoc SET SoLuongTon = SoLuongTon + @delta WHERE MaThuoc=@id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@delta", delta);
                cmd.Parameters.AddWithValue("@id", maThuoc);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Thuoc MapThuoc(MySqlDataReader r) => new Thuoc
        {
            MaThuoc    = r.GetInt32("MaThuoc"),
            TenThuoc   = r.GetString("TenThuoc"),
            MaDanhMuc  = r.IsDBNull(r.GetOrdinal("MaDanhMuc"))  ? (int?)null : r.GetInt32("MaDanhMuc"),
            TenDanhMuc = r.IsDBNull(r.GetOrdinal("TenDanhMuc")) ? ""         : r.GetString("TenDanhMuc"),
            MaNCC      = r.IsDBNull(r.GetOrdinal("MaNCC"))      ? (int?)null : r.GetInt32("MaNCC"),
            TenNCC     = r.IsDBNull(r.GetOrdinal("TenNCC"))     ? ""         : r.GetString("TenNCC"),
            DonVi      = r.GetString("DonVi"),
            GiaNhap    = r.GetDecimal("GiaNhap"),
            GiaBan     = r.GetDecimal("GiaBan"),
            SoLuongTon = r.GetInt32("SoLuongTon"),
            MoTa       = r.IsDBNull(r.GetOrdinal("MoTa")) ? "" : r.GetString("MoTa"),
            IsActive   = r.GetBoolean("IsActive"),
            NgayTao    = r.GetDateTime("NgayTao")
        };
    }

    public class LoThuocDAL
    {
        public List<LoThuoc> GetByThuoc(int maThuoc)
        {
            var list = new List<LoThuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT l.*, t.TenThuoc FROM LoThuoc l
                               JOIN Thuoc t ON l.MaThuoc = t.MaThuoc
                               WHERE l.MaThuoc=@id ORDER BY l.NgayHetHan";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", maThuoc);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapLo(rdr));
                }
            }
            return list;
        }

        public List<LoThuoc> GetTatCa()
        {
            var list = new List<LoThuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT l.*, t.TenThuoc FROM LoThuoc l
                               JOIN Thuoc t ON l.MaThuoc = t.MaThuoc
                               WHERE l.SoLuongTon > 0
                               ORDER BY l.NgayHetHan";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read()) list.Add(MapLo(rdr));
            }
            return list;
        }

        public List<LoThuoc> GetSapHetHan(int soNgay = 90)
        {
            var list = new List<LoThuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT l.*, t.TenThuoc FROM LoThuoc l
                               JOIN Thuoc t ON l.MaThuoc = t.MaThuoc
                               WHERE l.SoLuongTon > 0
                               AND l.NgayHetHan <= DATE_ADD(NOW(), INTERVAL @ng DAY)
                               ORDER BY l.NgayHetHan";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ng", soNgay);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapLo(rdr));
                }
            }
            return list;
        }

        public int Them(LoThuoc lo, MySqlConnection conn, MySqlTransaction tran)
        {
            string sql = @"INSERT INTO LoThuoc(MaThuoc,SoLoSX,NgaySX,NgayHetHan,SoLuongNhap,SoLuongTon,GiaNhap)
                           VALUES(@mt,@sl,@nsx,@nhh,@sln,@slt,@gn);
                           SELECT LAST_INSERT_ID();";
            using (var cmd = new MySqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@mt",  lo.MaThuoc);
                cmd.Parameters.AddWithValue("@sl",  (object)lo.SoLoSX ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nsx", (object)lo.NgaySX ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@nhh", lo.NgayHetHan);
                cmd.Parameters.AddWithValue("@sln", lo.SoLuongNhap);
                cmd.Parameters.AddWithValue("@slt", lo.SoLuongTon);
                cmd.Parameters.AddWithValue("@gn",  lo.GiaNhap);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool CapNhatSoLuong(int maLo, int delta, MySqlConnection conn, MySqlTransaction tran)
        {
            using (var cmd = new MySqlCommand(
                "UPDATE LoThuoc SET SoLuongTon = SoLuongTon + @delta WHERE MaLo=@id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@delta", delta);
                cmd.Parameters.AddWithValue("@id", maLo);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Lấy lô FEFO (First Expired First Out)
        public LoThuoc GetLoFEFO(int maThuoc, MySqlConnection conn, MySqlTransaction tran)
        {
            string sql = @"SELECT l.*, t.TenThuoc FROM LoThuoc l
                           JOIN Thuoc t ON l.MaThuoc=t.MaThuoc
                           WHERE l.MaThuoc=@id AND l.SoLuongTon>0 AND l.NgayHetHan > NOW()
                           ORDER BY l.NgayHetHan ASC LIMIT 1";
            using (var cmd = new MySqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", maThuoc);
                using (var rdr = cmd.ExecuteReader())
                    if (rdr.Read()) return MapLo(rdr);
            }
            return null;
        }

        private LoThuoc MapLo(MySqlDataReader r) => new LoThuoc
        {
            MaLo        = r.GetInt32("MaLo"),
            MaThuoc     = r.GetInt32("MaThuoc"),
            TenThuoc    = r.IsDBNull(r.GetOrdinal("TenThuoc")) ? "" : r.GetString("TenThuoc"),
            SoLoSX      = r.IsDBNull(r.GetOrdinal("SoLoSX"))   ? "" : r.GetString("SoLoSX"),
            NgaySX      = r.IsDBNull(r.GetOrdinal("NgaySX"))   ? (DateTime?)null : r.GetDateTime("NgaySX"),
            NgayHetHan  = r.GetDateTime("NgayHetHan"),
            SoLuongNhap = r.GetInt32("SoLuongNhap"),
            SoLuongTon  = r.GetInt32("SoLuongTon"),
            GiaNhap     = r.GetDecimal("GiaNhap"),
            NgayNhap    = r.GetDateTime("NgayNhap")
        };
    }
}
