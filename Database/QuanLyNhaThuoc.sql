-- ============================================
-- CSDL: Quản Lý Nhà Thuốc Tư Nhân
-- ============================================

CREATE DATABASE IF NOT EXISTS QuanLyNhaThuoc
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE QuanLyNhaThuoc;

-- Bảng Nhà Cung Cấp
CREATE TABLE NhaCungCap (
    MaNCC      INT AUTO_INCREMENT PRIMARY KEY,
    TenNCC     NVARCHAR(150) NOT NULL,
    DiaChi     NVARCHAR(255),
    SoDienThoai VARCHAR(20),
    Email      VARCHAR(100),
    GhiChu     NVARCHAR(255),
    IsActive   BIT NOT NULL DEFAULT 1,
    NgayTao    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Danh Mục Thuốc
CREATE TABLE DanhMucThuoc (
    MaDanhMuc  INT AUTO_INCREMENT PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa       NVARCHAR(255)
);

-- Bảng Thuốc
CREATE TABLE Thuoc (
    MaThuoc        INT AUTO_INCREMENT PRIMARY KEY,
    TenThuoc       NVARCHAR(200) NOT NULL,
    MaDanhMuc      INT,
    MaNCC          INT,
    DonVi          NVARCHAR(50)  NOT NULL,   -- viên, chai, hộp...
    GiaNhap        DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiaBan         DECIMAL(18,2) NOT NULL DEFAULT 0,
    SoLuongTon     INT           NOT NULL DEFAULT 0,
    MoTa           NVARCHAR(500),
    IsActive       BIT           NOT NULL DEFAULT 1,
    NgayTao        DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMucThuoc(MaDanhMuc),
    FOREIGN KEY (MaNCC)     REFERENCES NhaCungCap(MaNCC)
);

-- Bảng Lô Thuốc (quản lý hạn sử dụng)
CREATE TABLE LoThuoc (
    MaLo        INT AUTO_INCREMENT PRIMARY KEY,
    MaThuoc     INT NOT NULL,
    SoLoSX      VARCHAR(100),
    NgaySX      DATE,
    NgayHetHan  DATE NOT NULL,
    SoLuongNhap INT  NOT NULL DEFAULT 0,
    SoLuongTon  INT  NOT NULL DEFAULT 0,
    GiaNhap     DECIMAL(18,2) NOT NULL DEFAULT 0,
    NgayNhap    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MaThuoc) REFERENCES Thuoc(MaThuoc)
);

-- Bảng Phiếu Nhập Hàng
CREATE TABLE PhieuNhap (
    MaPhieuNhap  INT AUTO_INCREMENT PRIMARY KEY,
    MaNCC        INT,
    NgayNhap     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TongTien     DECIMAL(18,2) NOT NULL DEFAULT 0,
    GhiChu       NVARCHAR(255),
    NguoiNhap    NVARCHAR(100),
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);

-- Bảng Chi Tiết Phiếu Nhập
CREATE TABLE ChiTietPhieuNhap (
    MaCTPN      INT AUTO_INCREMENT PRIMARY KEY,
    MaPhieuNhap INT NOT NULL,
    MaThuoc     INT NOT NULL,
    MaLo        INT,
    SoLuong     INT           NOT NULL,
    GiaNhap     DECIMAL(18,2) NOT NULL,
    ThanhTien   DECIMAL(18,2) NOT NULL,
    NgayHetHan  DATE          NOT NULL,
    SoLo        VARCHAR(100),
    FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap),
    FOREIGN KEY (MaThuoc)     REFERENCES Thuoc(MaThuoc)
);

-- Bảng Hóa Đơn Bán Hàng
CREATE TABLE HoaDon (
    MaHoaDon   INT AUTO_INCREMENT PRIMARY KEY,
    NgayBan    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TenKhach   NVARCHAR(150),
    SoDienThoai VARCHAR(20),
    TongTien   DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia    DECIMAL(18,2) NOT NULL DEFAULT 0,
    ThanhToan  DECIMAL(18,2) NOT NULL DEFAULT 0,
    GhiChu     NVARCHAR(255),
    NguoiBan   NVARCHAR(100)
);

-- Bảng Chi Tiết Hóa Đơn
CREATE TABLE ChiTietHoaDon (
    MaCTHD     INT AUTO_INCREMENT PRIMARY KEY,
    MaHoaDon   INT NOT NULL,
    MaThuoc    INT NOT NULL,
    MaLo       INT,
    SoLuong    INT           NOT NULL,
    DonGia     DECIMAL(18,2) NOT NULL,
    ThanhTien  DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    FOREIGN KEY (MaThuoc)  REFERENCES Thuoc(MaThuoc)
);

-- Bảng Người Dùng
CREATE TABLE NguoiDung (
    MaNguoiDung INT AUTO_INCREMENT PRIMARY KEY,
    TenDangNhap VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau     VARCHAR(255)  NOT NULL,
    HoTen       NVARCHAR(150) NOT NULL,
    VaiTro      ENUM('Admin','NhanVien') NOT NULL DEFAULT 'NhanVien',
    IsActive    BIT NOT NULL DEFAULT 1,
    NgayTao     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- Dữ liệu mẫu
-- ============================================================

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro) VALUES
('admin', MD5('admin123'), 'Quản Trị Viên', 'Admin'),
('nhanvien', MD5('nv123'), 'Nhân Viên 1', 'NhanVien');

INSERT INTO DanhMucThuoc (TenDanhMuc, MoTa) VALUES
('Thuốc kháng sinh', 'Nhóm thuốc kháng sinh các loại'),
('Thuốc giảm đau - hạ sốt', 'Paracetamol, Ibuprofen...'),
('Thuốc tiêu hóa', 'Thuốc dạ dày, men vi sinh...'),
('Thuốc tim mạch', 'Thuốc huyết áp, tim mạch'),
('Vitamin & Thực phẩm chức năng', 'Vitamin tổng hợp, khoáng chất'),
('Thuốc ho - cảm cúm', 'Thuốc ho, sổ mũi, cảm lạnh');

INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai, Email) VALUES
('Công ty Dược Hậu Giang', 'Cần Thơ', '0292 3891 433', 'info@dhg.com.vn'),
('Công ty Traphaco', 'Hà Nội', '024 3827 5656', 'contact@traphaco.com.vn'),
('Công ty Pymepharco', 'Phú Yên', '0257 3842 288', 'info@pymepharco.com'),
('Công ty Imexpharm', 'Đồng Tháp', '0277 3852 579', 'info@imexpharm.com');

INSERT INTO Thuoc (TenThuoc, MaDanhMuc, MaNCC, DonVi, GiaNhap, GiaBan, SoLuongTon, MoTa) VALUES
('Paracetamol 500mg', 2, 1, 'Viên', 500, 1000, 500, 'Thuốc hạ sốt, giảm đau thông thường'),
('Amoxicillin 500mg', 1, 2, 'Viên', 2000, 3500, 300, 'Kháng sinh phổ rộng'),
('Omeprazol 20mg', 3, 3, 'Viên', 3000, 5000, 200, 'Thuốc dạ dày, ức chế bơm proton'),
('Vitamin C 1000mg', 5, 4, 'Viên', 1500, 2500, 400, 'Bổ sung Vitamin C'),
('Cetirizin 10mg', 6, 1, 'Viên', 1000, 2000, 250, 'Thuốc chống dị ứng'),
('Atorvastatin 20mg', 4, 2, 'Viên', 5000, 8000, 150, 'Thuốc mỡ máu'),
('Brucol Plus', 6, 3, 'Gói', 3500, 6000, 180, 'Thuốc cảm cúm tổng hợp'),
('Smecta', 3, 4, 'Gói', 4000, 7000, 120, 'Điều trị tiêu chảy cấp');

-- Lô thuốc mẫu
INSERT INTO LoThuoc (MaThuoc, SoLoSX, NgaySX, NgayHetHan, SoLuongNhap, SoLuongTon, GiaNhap) VALUES
(1, 'PC2024001', '2024-01-01', '2026-12-31', 500, 500, 500),
(2, 'AM2024001', '2024-02-01', '2026-06-30', 300, 300, 2000),
(3, 'OM2024001', '2024-03-01', '2027-03-01', 200, 200, 3000),
(4, 'VC2024001', '2024-01-15', '2025-12-31', 400, 400, 1500),
(5, 'CE2024001', '2024-04-01', '2026-04-01', 250, 250, 1000),
(6, 'AT2024001', '2024-05-01', '2027-05-01', 150, 150, 5000),
(7, 'BR2024001', '2024-06-01', '2026-06-01', 180, 180, 3500),
(8, 'SM2024001', '2024-07-01', '2026-07-01', 120, 120, 4000);
