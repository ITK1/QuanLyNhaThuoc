# 💊 Phần Mềm Quản Lý Nhà Thuốc Tư Nhân

## Giới thiệu
Phần mềm quản lý nhà thuốc tư nhân đầy đủ chức năng, xây dựng bằng **C# WinForms** + **MySQL**.

---

## Chức năng chính

| Module | Mô tả |
|--------|-------|
| 🏠 **Trang chủ (Dashboard)** | Thống kê tổng quan, cảnh báo thuốc sắp hết hàng / hết hạn |
| 🛒 **Bán thuốc (POS)** | Giao diện bán hàng nhanh, tìm thuốc, giỏ hàng, thanh toán |
| 💊 **Quản lý thuốc** | Thêm/sửa/xóa thuốc, phân loại danh mục, lọc tìm kiếm |
| 📦 **Nhập hàng** | Tạo phiếu nhập, quản lý lô thuốc, lưu lịch sử nhập hàng |
| 📋 **Kiểm kho** | Tổng hợp tồn kho, chi tiết theo lô, giá trị tồn |
| ⏰ **Hạn sử dụng** | Cảnh báo hết hạn theo màu sắc (đỏ/cam/vàng) |
| 🏭 **Nhà cung cấp** | Quản lý danh sách NCC, thông tin liên hệ |
| 📊 **Báo cáo** | Doanh thu theo ngày, top thuốc bán chạy |
| 👥 **Người dùng** | Quản lý tài khoản, phân quyền Admin/NhanVien |

---

## Yêu cầu hệ thống

- **Visual Studio** 2019 / 2022
- **.NET Framework** 4.7.2
- **MySQL Server** 5.7+ hoặc 8.0+
- **NuGet Package**: `MySql.Data` 8.0.33

---

## Hướng dẫn cài đặt

### Bước 1: Tạo Database MySQL

Mở **MySQL Workbench** hoặc **phpMyAdmin**, chạy file:
```
Database/QuanLyNhaThuoc.sql
```

File này sẽ tạo đầy đủ:
- Database `QuanLyNhaThuoc`
- Tất cả các bảng
- Dữ liệu mẫu (thuốc, nhà cung cấp, tài khoản)

### Bước 2: Cấu hình kết nối

Mở file `App.config`, sửa connection string:
```xml
<add name="NhaThuocDB"
     connectionString="Server=localhost;Port=3306;Database=QuanLyNhaThuoc;Uid=root;Pwd=YOUR_PASSWORD;CharSet=utf8mb4;"
     providerName="MySql.Data.MySqlClient" />
```

Thay `YOUR_PASSWORD` bằng mật khẩu MySQL của bạn.

### Bước 3: Cài NuGet Package

Mở **Package Manager Console** trong Visual Studio:
```
Install-Package MySql.Data -Version 8.0.33
```

Hoặc chuột phải vào project → **Manage NuGet Packages** → tìm `MySql.Data`.

### Bước 4: Build và Run

- Nhấn **F5** hoặc **Ctrl+F5** để chạy
- Đăng nhập với tài khoản mặc định:

| Tài khoản | Mật khẩu | Vai trò |
|-----------|----------|---------|
| `admin`   | `admin123` | Admin |
| `nhanvien`| `nv123`    | Nhân viên |

---

## Cấu trúc dự án

```
QuanLyNhaThuoc/
├── Database/
│   └── QuanLyNhaThuoc.sql      ← Script tạo CSDL
├── Models/
│   └── Models.cs               ← Các class entity
├── DAL/                        ← Data Access Layer
│   ├── DatabaseHelper.cs
│   ├── NguoiDungDAL.cs         ← (chứa cả DanhMucDAL, NhaCungCapDAL)
│   ├── ThuocDAL.cs             ← (chứa cả LoThuocDAL)
│   ├── HoaDonDAL.cs            ← (chứa cả PhieuNhapDAL)
│   └── BaoCaoDAL.cs
├── Forms/                      ← Giao diện WinForms
│   ├── frmDangNhap.cs          ← Màn hình đăng nhập
│   ├── frmMain.cs              ← Cửa sổ chính + sidebar
│   ├── ucDashboard.cs          ← Trang chủ
│   ├── ucBanHang.cs            ← Bán thuốc (POS)
│   ├── ucQuanLyThuoc.cs        ← Quản lý thuốc
│   ├── ucNhapHangVaKiemKho.cs  ← Nhập hàng + Kiểm kho + Hạn SD + NCC
│   └── ucBaoCaoVaNguoiDung.cs  ← Báo cáo + Người dùng
├── Session.cs                  ← Quản lý phiên đăng nhập
├── Program.cs                  ← Entry point
├── App.config                  ← Cấu hình kết nối DB
└── QuanLyNhaThuoc.csproj
```

---

## Kiến trúc phần mềm

```
UI Layer (WinForms)
      ↓
Session (Phiên đăng nhập)
      ↓
DAL (Data Access Layer)
      ↓
MySQL Database
```

### Tính năng kỹ thuật nổi bật:
- **Transaction** khi tạo phiếu nhập / hóa đơn (đảm bảo toàn vẹn dữ liệu)
- **FEFO** (First Expired First Out) – tự động chọn lô hết hạn sớm nhất khi bán
- **Soft delete** – xóa mềm, không mất dữ liệu lịch sử
- **MD5 hash** mật khẩu
- **Cảnh báo màu** tồn kho thấp và hạn sử dụng sắp hết
- Phân quyền **Admin / NhanVien**

---

## Tài khoản demo

```
Admin:     admin / admin123
Nhân viên: nhanvien / nv123
```

---

## Ghi chú cho đồ án

- Chỉnh sửa tên nhà thuốc trong `App.config` → key `TenNhaThuoc`
- Ngưỡng cảnh báo tồn kho: key `SoLuongCanhBaoHetHang` (mặc định 20)
- Ngưỡng cảnh báo hạn dùng: key `SoNgayCanhBaoHetHan` (mặc định 90 ngày)
