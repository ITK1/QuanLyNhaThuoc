using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc.DAL
{
    public class PhieuNhapDAL
    {
        private readonly ThuocDAL _thuocDAL = new ThuocDAL();
        private readonly LoThuocDAL _loDAL = new LoThuocDAL();

        public List<PhieuNhap> GetAll(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            var list = new List<PhieuNhap>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT pn.*, ncc.TenNCC FROM PhieuNhap pn
                               LEFT JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                               WHERE 1=1";
                if (tuNgay.HasValue)  sql += " AND pn.NgayNhap >= @tn";
                if (denNgay.HasValue) sql += " AND pn.NgayNhap <= @dn";
                sql += " ORDER BY pn.NgayNhap DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (tuNgay.HasValue)  cmd.Parameters.AddWithValue("@tn", tuNgay.Value.Date);
                    if (denNgay.HasValue) cmd.Parameters.AddWithValue("@dn", denNgay.Value.Date.AddDays(1).AddSeconds(-1));
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapPhieuNhap(rdr));
                }
            }
            return list;
        }

        public List<ChiTietPhieuNhap> GetChiTiet(int maPhieuNhap)
        {
            var list = new List<ChiTietPhieuNhap>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT ct.*, t.TenThuoc, t.DonVi FROM ChiTietPhieuNhap ct
                               JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                               WHERE ct.MaPhieuNhap=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", maPhieuNhap);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapCTPN(rdr));
                }
            }
            return list;
        }

        public bool TaoPhieuNhap(PhieuNhap phieu, List<ChiTietPhieuNhap> chiTiet)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Tạo phiếu nhập
                        string sqlPN = @"INSERT INTO PhieuNhap(MaNCC,NgayNhap,TongTien,GhiChu,NguoiNhap)
                                        VALUES(@ncc,@nn,@tt,@gc,@ng);
                                        SELECT LAST_INSERT_ID();";
                        int maPN;
                        using (var cmd = new MySqlCommand(sqlPN, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ncc", (object)phieu.MaNCC ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@nn",  phieu.NgayNhap);
                            cmd.Parameters.AddWithValue("@tt",  phieu.TongTien);
                            cmd.Parameters.AddWithValue("@gc",  (object)phieu.GhiChu ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ng",  (object)phieu.NguoiNhap ?? DBNull.Value);
                            maPN = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Thêm chi tiết + lô thuốc
                        foreach (var ct in chiTiet)
                        {
                            // Tạo lô thuốc mới
                            var lo = new LoThuoc
                            {
                                MaThuoc     = ct.MaThuoc,
                                SoLoSX      = ct.SoLo,
                                NgayHetHan  = ct.NgayHetHan,
                                SoLuongNhap = ct.SoLuong,
                                SoLuongTon  = ct.SoLuong,
                                GiaNhap     = ct.GiaNhap
                            };
                            int maLo = _loDAL.Them(lo, conn, tran);

                            // Thêm chi tiết phiếu nhập
                            string sqlCT = @"INSERT INTO ChiTietPhieuNhap
                                            (MaPhieuNhap,MaThuoc,MaLo,SoLuong,GiaNhap,ThanhTien,NgayHetHan,SoLo)
                                            VALUES(@mpn,@mt,@ml,@sl,@gn,@tt,@nhh,@slo)";
                            using (var cmd = new MySqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@mpn", maPN);
                                cmd.Parameters.AddWithValue("@mt",  ct.MaThuoc);
                                cmd.Parameters.AddWithValue("@ml",  maLo);
                                cmd.Parameters.AddWithValue("@sl",  ct.SoLuong);
                                cmd.Parameters.AddWithValue("@gn",  ct.GiaNhap);
                                cmd.Parameters.AddWithValue("@tt",  ct.ThanhTien);
                                cmd.Parameters.AddWithValue("@nhh", ct.NgayHetHan);
                                cmd.Parameters.AddWithValue("@slo", (object)ct.SoLo ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }

                            // Cập nhật tồn kho thuốc
                            _thuocDAL.CapNhatSoLuong(ct.MaThuoc, ct.SoLuong, conn, tran);
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private PhieuNhap MapPhieuNhap(MySqlDataReader r) => new PhieuNhap
        {
            MaPhieuNhap = r.GetInt32("MaPhieuNhap"),
            MaNCC       = r.IsDBNull(r.GetOrdinal("MaNCC")) ? (int?)null : r.GetInt32("MaNCC"),
            TenNCC      = r.IsDBNull(r.GetOrdinal("TenNCC")) ? "" : r.GetString("TenNCC"),
            NgayNhap    = r.GetDateTime("NgayNhap"),
            TongTien    = r.GetDecimal("TongTien"),
            GhiChu      = r.IsDBNull(r.GetOrdinal("GhiChu")) ? "" : r.GetString("GhiChu"),
            NguoiNhap   = r.IsDBNull(r.GetOrdinal("NguoiNhap")) ? "" : r.GetString("NguoiNhap")
        };

        private ChiTietPhieuNhap MapCTPN(MySqlDataReader r) => new ChiTietPhieuNhap
        {
            MaCTPN      = r.GetInt32("MaCTPN"),
            MaPhieuNhap = r.GetInt32("MaPhieuNhap"),
            MaThuoc     = r.GetInt32("MaThuoc"),
            TenThuoc    = r.GetString("TenThuoc"),
            DonVi       = r.GetString("DonVi"),
            SoLuong     = r.GetInt32("SoLuong"),
            GiaNhap     = r.GetDecimal("GiaNhap"),
            ThanhTien   = r.GetDecimal("ThanhTien"),
            NgayHetHan  = r.GetDateTime("NgayHetHan"),
            SoLo        = r.IsDBNull(r.GetOrdinal("SoLo")) ? "" : r.GetString("SoLo")
        };
    }

    public class HoaDonDAL
    {
        private readonly ThuocDAL _thuocDAL = new ThuocDAL();
        private readonly LoThuocDAL _loDAL = new LoThuocDAL();

        public List<HoaDon> GetAll(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            var list = new List<HoaDon>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM HoaDon WHERE 1=1";
                if (tuNgay.HasValue)  sql += " AND NgayBan >= @tn";
                if (denNgay.HasValue) sql += " AND NgayBan <= @dn";
                sql += " ORDER BY NgayBan DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (tuNgay.HasValue)  cmd.Parameters.AddWithValue("@tn", tuNgay.Value.Date);
                    if (denNgay.HasValue) cmd.Parameters.AddWithValue("@dn", denNgay.Value.Date.AddDays(1).AddSeconds(-1));
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapHoaDon(rdr));
                }
            }
            return list;
        }

        public HoaDon GetById(int maHoaDon)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT * FROM HoaDon WHERE MaHoaDon=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", maHoaDon);
                    using (var rdr = cmd.ExecuteReader())
                        if (rdr.Read()) return MapHoaDon(rdr);
                }
            }
            return null;
        }

        public List<ChiTietHoaDon> GetChiTiet(int maHoaDon)
        {
            var list = new List<ChiTietHoaDon>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT ct.*, t.TenThuoc, t.DonVi FROM ChiTietHoaDon ct
                               JOIN Thuoc t ON ct.MaThuoc = t.MaThuoc
                               WHERE ct.MaHoaDon=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", maHoaDon);
                    using (var rdr = cmd.ExecuteReader())
                        while (rdr.Read()) list.Add(MapCTHD(rdr));
                }
            }
            return list;
        }

        public int TaoHoaDon(HoaDon hd, List<ChiTietHoaDon> chiTiet)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Kiểm tra tồn kho
                        foreach (var ct in chiTiet)
                        {
                            var thuoc = _thuocDAL.GetById(ct.MaThuoc);
                            if (thuoc == null || thuoc.SoLuongTon < ct.SoLuong)
                                throw new Exception($"Thuốc '{ct.TenThuoc}' không đủ tồn kho!");
                        }

                        // 2. Tạo hóa đơn
                        string sqlHD = @"INSERT INTO HoaDon(NgayBan,TenKhach,SoDienThoai,TongTien,GiamGia,ThanhToan,GhiChu,NguoiBan)
                                        VALUES(@nb,@tk,@sdt,@tt,@gg,@thanh,@gc,@nb2);
                                        SELECT LAST_INSERT_ID();";
                        int maHD;
                        using (var cmd = new MySqlCommand(sqlHD, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@nb",    hd.NgayBan);
                            cmd.Parameters.AddWithValue("@tk",    (object)hd.TenKhach     ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@sdt",   (object)hd.SoDienThoai  ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tt",    hd.TongTien);
                            cmd.Parameters.AddWithValue("@gg",    hd.GiamGia);
                            cmd.Parameters.AddWithValue("@thanh", hd.ThanhToan);
                            cmd.Parameters.AddWithValue("@gc",    (object)hd.GhiChu       ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@nb2",   (object)hd.NguoiBan     ?? DBNull.Value);
                            maHD = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Thêm chi tiết, trừ kho
                        foreach (var ct in chiTiet)
                        {
                            // Lấy lô FEFO
                            var lo = _loDAL.GetLoFEFO(ct.MaThuoc, conn, tran);
                            int? maLo = lo?.MaLo;

                            string sqlCT = @"INSERT INTO ChiTietHoaDon(MaHoaDon,MaThuoc,MaLo,SoLuong,DonGia,ThanhTien)
                                            VALUES(@mhd,@mt,@ml,@sl,@dg,@tt)";
                            using (var cmd = new MySqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@mhd", maHD);
                                cmd.Parameters.AddWithValue("@mt",  ct.MaThuoc);
                                cmd.Parameters.AddWithValue("@ml",  (object)maLo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@sl",  ct.SoLuong);
                                cmd.Parameters.AddWithValue("@dg",  ct.DonGia);
                                cmd.Parameters.AddWithValue("@tt",  ct.ThanhTien);
                                cmd.ExecuteNonQuery();
                            }

                            // Trừ tồn kho lô
                            if (maLo.HasValue)
                                _loDAL.CapNhatSoLuong(maLo.Value, -ct.SoLuong, conn, tran);

                            // Trừ tổng tồn thuốc
                            _thuocDAL.CapNhatSoLuong(ct.MaThuoc, -ct.SoLuong, conn, tran);
                        }

                        tran.Commit();
                        return maHD;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private HoaDon MapHoaDon(MySqlDataReader r) => new HoaDon
        {
            MaHoaDon    = r.GetInt32("MaHoaDon"),
            NgayBan     = r.GetDateTime("NgayBan"),
            TenKhach    = r.IsDBNull(r.GetOrdinal("TenKhach"))    ? "" : r.GetString("TenKhach"),
            SoDienThoai = r.IsDBNull(r.GetOrdinal("SoDienThoai")) ? "" : r.GetString("SoDienThoai"),
            TongTien    = r.GetDecimal("TongTien"),
            GiamGia     = r.GetDecimal("GiamGia"),
            ThanhToan   = r.GetDecimal("ThanhToan"),
            GhiChu      = r.IsDBNull(r.GetOrdinal("GhiChu"))    ? "" : r.GetString("GhiChu"),
            NguoiBan    = r.IsDBNull(r.GetOrdinal("NguoiBan"))  ? "" : r.GetString("NguoiBan")
        };

        private ChiTietHoaDon MapCTHD(MySqlDataReader r) => new ChiTietHoaDon
        {
            MaCTHD    = r.GetInt32("MaCTHD"),
            MaHoaDon  = r.GetInt32("MaHoaDon"),
            MaThuoc   = r.GetInt32("MaThuoc"),
            TenThuoc  = r.GetString("TenThuoc"),
            DonVi     = r.GetString("DonVi"),
            MaLo      = r.IsDBNull(r.GetOrdinal("MaLo")) ? (int?)null : r.GetInt32("MaLo"),
            SoLuong   = r.GetInt32("SoLuong"),
            DonGia    = r.GetDecimal("DonGia"),
            ThanhTien = r.GetDecimal("ThanhTien")
        };
    }
}
