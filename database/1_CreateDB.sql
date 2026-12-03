-- ==============================================================================
-- TẠO MỚI CẤU TRÚC CƠ SỞ DỮ LIỆU HOTEL MANAGEMENT (17 BẢNG & RÀNG BUỘC)
-- (Áp dụng kiến trúc 3 lớp tương đồng với MiniSupermarket)
-- ==============================================================================
USE master;
GO

IF DB_ID(N'HotelManagement') IS NOT NULL
BEGIN
    ALTER DATABASE HotelManagement SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelManagement;
END;
GO

CREATE DATABASE HotelManagement;
GO

USE HotelManagement;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ==============================================================================
-- PHẦN 1: TẠO CẤU TRÚC BẢNG & RÀNG BUỘC
-- ==============================================================================

-- 1. Bảng Tham Số (cấu hình vận hành hệ thống)
CREATE TABLE ThamSo (
    TenThamSo VARCHAR(50) PRIMARY KEY,
    GiaTri DECIMAL(18,2) NOT NULL,
    MoTa NVARCHAR(200)
);

-- 2. Bảng Loại Phòng
CREATE TABLE LoaiPhong (
    MaLoaiPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiPhong NVARCHAR(100) NOT NULL UNIQUE,
    GiaTheoDem DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiaTheoGio DECIMAL(18,2) NOT NULL DEFAULT 0,
    SoNguoiToiDa INT NOT NULL DEFAULT 2,
    MoTa NVARCHAR(500),
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'HOAT_DONG',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_LoaiPhong_TrangThai CHECK (TrangThai IN ('HOAT_DONG', 'NGUNG_HOAT_DONG'))
);

-- 3. Bảng Phòng
CREATE TABLE Phong (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    SoPhong VARCHAR(20) NOT NULL UNIQUE,
    Tang INT NOT NULL DEFAULT 1,
    MaLoaiPhong INT NOT NULL,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'TRONG',
    GhiChu NVARCHAR(500),
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_Phong_TrangThai CHECK (TrangThai IN ('TRONG', 'DA_DAT', 'DANG_THUE', 'BAO_TRI', 'NGUNG_HOAT_DONG')),
    FOREIGN KEY (MaLoaiPhong) REFERENCES LoaiPhong(MaLoaiPhong)
);

-- 4. Bảng Dịch Vụ & Minibar
CREATE TABLE DichVu (
    MaDV INT IDENTITY(1,1) PRIMARY KEY,
    TenDV NVARCHAR(200) NOT NULL UNIQUE,
    LoaiDV VARCHAR(50) NOT NULL DEFAULT 'DICH_VU',
    DonViTinh NVARCHAR(30) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'DANG_KINH_DOANH',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_DichVu_Loai CHECK (LoaiDV IN ('DICH_VU', 'MINIBAR')),
    CONSTRAINT CHK_DichVu_TrangThai CHECK (TrangThai IN ('DANG_KINH_DOANH', 'NGUNG_KINH_DOANH'))
);

-- 5. Bảng Nhà Cung Cấp (vật tư, tiện nghi, đồ dùng khách sạn)
CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(200) NOT NULL,
    SoDienThoai VARCHAR(15),
    Email VARCHAR(150),
    DiaChi NVARCHAR(300),
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'DANG_HOP_TAC',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_NhaCungCap_TrangThai CHECK (TrangThai IN ('DANG_HOP_TAC', 'NGUNG_HOP_TAC'))
);

-- 6. Bảng Vật Tư Khách Sạn (kho tiện nghi, đồ tiêu hao, minibar)
CREATE TABLE VatTu (
    MaVT INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT NOT NULL,
    TenVT NVARCHAR(200) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    DonGiaNhapThoaThuan DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiaNhap DECIMAL(18,2) NOT NULL DEFAULT 0,
    SoLuongTon INT NOT NULL DEFAULT 0,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'DANG_SU_DUNG',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_VatTu_TrangThai CHECK (TrangThai IN ('DANG_SU_DUNG', 'NGUNG_SU_DUNG')),
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);

-- 7. Bảng Nhân Viên
CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoLot NVARCHAR(100) NOT NULL,
    Ten NVARCHAR(50) NOT NULL,
    GioiTinh VARCHAR(20) NOT NULL DEFAULT 'KHONG_CONG_BO',
    SoDienThoai VARCHAR(15),
    DiaChi NVARCHAR(300),
    TenDangNhap VARCHAR(100) NOT NULL UNIQUE,
    MatKhauHash VARCHAR(255) NOT NULL,
    VaiTro VARCHAR(50) NOT NULL DEFAULT 'LE_TAN',
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'HOAT_DONG',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_NhanVien_GioiTinh CHECK (GioiTinh IN ('NAM', 'NU', 'KHONG_CONG_BO')),
    CONSTRAINT CHK_NhanVien_VaiTro CHECK (VaiTro IN ('ADMIN', 'QUAN_LY', 'LE_TAN', 'NHAN_VIEN_KHO')),
    CONSTRAINT CHK_NhanVien_TrangThai CHECK (TrangThai IN ('HOAT_DONG', 'KHOA'))
);

-- 8. Bảng Khách Hàng
CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(150) NOT NULL,
    SoDienThoai VARCHAR(15) UNIQUE,
    CCCD VARCHAR(20),
    DiaChi NVARCHAR(300),
    DiemTichLuy INT NOT NULL DEFAULT 0,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'HOAT_DONG',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_KhachHang_TrangThai CHECK (TrangThai IN ('HOAT_DONG', 'KHOA'))
);
CREATE UNIQUE INDEX UX_KhachHang_CCCD ON KhachHang(CCCD) WHERE CCCD IS NOT NULL;

-- 9. Bảng Đặt Phòng
CREATE TABLE DatPhong (
    MaDP INT IDENTITY(1,1) PRIMARY KEY,
    MaNV INT NOT NULL,
    MaKH INT NOT NULL,
    MaPhong INT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    NgayNhanPhongDuKien DATETIME NOT NULL,
    NgayTraPhongDuKien DATETIME NOT NULL,
    NgayNhanPhongThucTe DATETIME,
    NgayTraPhongThucTe DATETIME,
    SoNguoi INT NOT NULL DEFAULT 1,
    TienCoc DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'DA_DAT',
    GhiChu NVARCHAR(500),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_DatPhong_TrangThai CHECK (TrangThai IN ('DA_DAT', 'DANG_O', 'DA_TRA_PHONG', 'DA_HUY')),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

-- 10. Bảng Chương Trình Khuyến Mãi
CREATE TABLE CTKhuyenMai (
    MaCTKM INT IDENTITY(1,1) PRIMARY KEY,
    TenCTKM NVARCHAR(200) NOT NULL,
    LoaiKhuyenMai VARCHAR(50) NOT NULL,
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    MoTa NVARCHAR(500),
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'DANG_HIEU_LUC',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    CONSTRAINT CHK_CTKM_Loai CHECK (LoaiKhuyenMai IN ('LOAI_PHONG', 'HOA_DON')),
    CONSTRAINT CHK_CTKM_TrangThai CHECK (TrangThai IN ('CHUA_BAT_DAU', 'DANG_HIEU_LUC', 'DA_KET_THUC', 'DA_HUY'))
);

-- 11. Bảng Khuyến Mãi Theo Loại Phòng
CREATE TABLE KMTheoLoaiPhong (
    MaCTKM INT NOT NULL,
    MaLoaiPhong INT NOT NULL,
    PhanTramGiamGia DECIMAL(5,2) NOT NULL,
    PRIMARY KEY (MaCTKM, MaLoaiPhong),
    FOREIGN KEY (MaCTKM) REFERENCES CTKhuyenMai(MaCTKM),
    FOREIGN KEY (MaLoaiPhong) REFERENCES LoaiPhong(MaLoaiPhong)
);

-- 12. Bảng Khuyến Mãi Theo Hóa Đơn
CREATE TABLE KMTheoHoaDon (
    MaCTKM INT NOT NULL,
    MucHoaDonToiThieu DECIMAL(18,2) NOT NULL,
    SoTienGiam DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaCTKM, MucHoaDonToiThieu),
    FOREIGN KEY (MaCTKM) REFERENCES CTKhuyenMai(MaCTKM)
);

-- 13. Bảng Phiếu Nhập Vật Tư
CREATE TABLE PhieuNhap (
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT NOT NULL,
    MaNV INT NOT NULL,
    MaNVXacNhan INT,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    NgayXacNhan DATETIME,
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'CHO_XAC_NHAN',
    GhiChu NVARCHAR(500),
    CONSTRAINT CHK_PhieuNhap_TrangThai CHECK (TrangThai IN ('CHO_XAC_NHAN', 'DA_XAC_NHAN', 'DA_HUY')),
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaNVXacNhan) REFERENCES NhanVien(MaNV)
);

-- 14. Bảng Chi Tiết Phiếu Nhập Vật Tư
CREATE TABLE ChiTietPhieuNhap (
    MaPN INT NOT NULL,
    MaVT INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaPN, MaVT),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    FOREIGN KEY (MaVT) REFERENCES VatTu(MaVT)
);

-- 15. Bảng Hóa Đơn Thanh Toán
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaDP INT NULL,
    MaNV INT NOT NULL,
    MaKH INT NULL,
    MaCTKMDonHang INT NULL,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    TamTinh DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienGiamDonHang DECIMAL(18,2) NOT NULL DEFAULT 0,
    DiemSuDung INT NOT NULL DEFAULT 0,
    TienGiamDiem DECIMAL(18,2) NOT NULL DEFAULT 0,
    DiemDuocCong INT NOT NULL DEFAULT 0,
    TyLeVAT DECIMAL(5,2) NOT NULL DEFAULT 0,
    TienVAT DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienCocDaTru DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,2) NOT NULL DEFAULT 0,
    PhuongThucThanhToan VARCHAR(50),
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'CHO_THANH_TOAN',
    CONSTRAINT CHK_HoaDon_TrangThai CHECK (TrangThai IN ('CHO_THANH_TOAN', 'HOAN_TAT', 'DA_HUY')),
    CONSTRAINT CHK_HoaDon_ThanhToan CHECK (PhuongThucThanhToan IN ('TIEN_MAT', 'CHUYEN_KHOAN', 'THE', 'KHAC') OR PhuongThucThanhToan IS NULL),
    FOREIGN KEY (MaDP) REFERENCES DatPhong(MaDP),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaCTKMDonHang) REFERENCES CTKhuyenMai(MaCTKM)
);

-- 16. Bảng Chi Tiết Hóa Đơn (Tiền phòng & Dịch vụ sử dụng)
CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    LoaiMuc VARCHAR(30) NOT NULL,
    MaPhong INT NULL,
    MaDV INT NULL,
    MaCTKM INT NULL,
    TenMuc NVARCHAR(250) NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    ThanhTien DECIMAL(18,2) NOT NULL,
    CONSTRAINT CHK_CTHD_LoaiMuc CHECK (LoaiMuc IN ('TIEN_PHONG', 'DICH_VU')),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong),
    FOREIGN KEY (MaDV) REFERENCES DichVu(MaDV),
    FOREIGN KEY (MaCTKM) REFERENCES CTKhuyenMai(MaCTKM)
);

-- 17. Bảng Giao Dịch Điểm
CREATE TABLE GiaoDichDiem (
    MaGDDiem INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NOT NULL,
    MaHD INT NULL,
    MaNV INT NULL,
    LoaiGiaoDich VARCHAR(50) NOT NULL,
    SoDiemThayDoi INT NOT NULL,
    DiemTruoc INT NOT NULL,
    DiemSau INT NOT NULL,
    ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
    GhiChu NVARCHAR(500),
    CONSTRAINT CHK_GDDiem_Loai CHECK (LoaiGiaoDich IN ('CONG', 'SU_DUNG', 'HOAN_DIEM', 'DIEU_CHINH')),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
