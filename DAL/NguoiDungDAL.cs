using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.DAL
{
    public class NguoiDungDAL
    {
        private static string MD5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public NguoiDung DangNhap(string tenDangNhap, string matKhau)
        {
            string hash = MD5Hash(matKhau);
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM NguoiDung WHERE TenDangNhap=@tn AND MatKhau=@mk AND IsActive=1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn", tenDangNhap);
                    cmd.Parameters.AddWithValue("@mk", hash);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                            return MapNguoiDung(rdr);
                    }
                }
            }
            return null;
        }

        public List<NguoiDung> GetAll()
        {
            var list = new List<NguoiDung>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT * FROM NguoiDung ORDER BY MaNguoiDung", conn))
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read()) list.Add(MapNguoiDung(rdr));
            }
            return list;
        }

        public bool ThemNguoiDung(NguoiDung nd)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO NguoiDung(TenDangNhap,MatKhau,HoTen,VaiTro,IsActive)
                               VALUES(@tn,MD5(@mk),@ht,@vt,1)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn", nd.TenDangNhap);
                    cmd.Parameters.AddWithValue("@mk", nd.MatKhau);
                    cmd.Parameters.AddWithValue("@ht", nd.HoTen);
                    cmd.Parameters.AddWithValue("@vt", nd.VaiTro);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DoiMatKhau(int maNguoiDung, string matKhauCu, string matKhauMoi)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE NguoiDung SET MatKhau=MD5(@mkm)
                               WHERE MaNguoiDung=@id AND MatKhau=MD5(@mkc)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mkm", matKhauMoi);
                    cmd.Parameters.AddWithValue("@id", maNguoiDung);
                    cmd.Parameters.AddWithValue("@mkc", matKhauCu);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private NguoiDung MapNguoiDung(MySqlDataReader rdr) => new NguoiDung
        {
            MaNguoiDung = rdr.GetInt32("MaNguoiDung"),
            TenDangNhap = rdr.GetString("TenDangNhap"),
            HoTen       = rdr.GetString("HoTen"),
            VaiTro      = rdr.GetString("VaiTro"),
            IsActive    = rdr.GetBoolean("IsActive"),
            NgayTao     = rdr.GetDateTime("NgayTao")
        };
    }

    public class DanhMucDAL
    {
        public List<DanhMucThuoc> GetAll()
        {
            var list = new List<DanhMucThuoc>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT * FROM DanhMucThuoc ORDER BY TenDanhMuc", conn))
                using (var rdr = cmd.ExecuteReader())
                    while (rdr.Read())
                        list.Add(new DanhMucThuoc
                        {
                            MaDanhMuc  = rdr.GetInt32("MaDanhMuc"),
                            TenDanhMuc = rdr.GetString("TenDanhMuc"),
                            MoTa       = rdr.IsDBNull(rdr.GetOrdinal("MoTa")) ? "" : rdr.GetString("MoTa")
                        });
            }
            return list;
        }

        public bool Them(DanhMucThuoc dm)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("INSERT INTO DanhMucThuoc(TenDanhMuc,MoTa) VALUES(@tn,@mt)", conn))
                {
                    cmd.Parameters.AddWithValue("@tn", dm.TenDanhMuc);
                    cmd.Parameters.AddWithValue("@mt", (object)dm.MoTa ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(DanhMucThuoc dm)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("UPDATE DanhMucThuoc SET TenDanhMuc=@tn,MoTa=@mt WHERE MaDanhMuc=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@tn", dm.TenDanhMuc);
                    cmd.Parameters.AddWithValue("@mt", (object)dm.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", dm.MaDanhMuc);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(int maDanhMuc)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("DELETE FROM DanhMucThuoc WHERE MaDanhMuc=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", maDanhMuc);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }

    public class NhaCungCapDAL
    {
        public List<NhaCungCap> GetAll(bool? isActive = true)
        {
            var list = new List<NhaCungCap>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM NhaCungCap" + (isActive.HasValue ? " WHERE IsActive=@ia" : "") + " ORDER BY TenNCC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (isActive.HasValue) cmd.Parameters.AddWithValue("@ia", isActive.Value ? 1 : 0);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapNCC(rdr));
                }
            }
            return list;
        }

        public bool Them(NhaCungCap ncc)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO NhaCungCap(TenNCC,DiaChi,SoDienThoai,Email,GhiChu,IsActive)
                               VALUES(@tn,@dc,@sdt,@em,@gc,1)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn",  ncc.TenNCC);
                    cmd.Parameters.AddWithValue("@dc",  (object)ncc.DiaChi       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sdt", (object)ncc.SoDienThoai  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@em",  (object)ncc.Email        ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gc",  (object)ncc.GhiChu       ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(NhaCungCap ncc)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE NhaCungCap SET TenNCC=@tn,DiaChi=@dc,SoDienThoai=@sdt,
                               Email=@em,GhiChu=@gc WHERE MaNCC=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tn",  ncc.TenNCC);
                    cmd.Parameters.AddWithValue("@dc",  (object)ncc.DiaChi       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sdt", (object)ncc.SoDienThoai  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@em",  (object)ncc.Email        ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gc",  (object)ncc.GhiChu       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id",  ncc.MaNCC);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaMem(int maNCC)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("UPDATE NhaCungCap SET IsActive=0 WHERE MaNCC=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", maNCC);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private NhaCungCap MapNCC(MySqlDataReader r) => new NhaCungCap
        {
            MaNCC       = r.GetInt32("MaNCC"),
            TenNCC      = r.GetString("TenNCC"),
            DiaChi      = r.IsDBNull(r.GetOrdinal("DiaChi"))      ? "" : r.GetString("DiaChi"),
            SoDienThoai = r.IsDBNull(r.GetOrdinal("SoDienThoai")) ? "" : r.GetString("SoDienThoai"),
            Email       = r.IsDBNull(r.GetOrdinal("Email"))       ? "" : r.GetString("Email"),
            GhiChu      = r.IsDBNull(r.GetOrdinal("GhiChu"))      ? "" : r.GetString("GhiChu"),
            IsActive    = r.GetBoolean("IsActive"),
            NgayTao     = r.GetDateTime("NgayTao")
        };
    }
}
