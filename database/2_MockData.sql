-- ==============================================================================
-- NẠP DỮ LIỆU MẪU (MOCK DATA) CHO CƠ SỞ DỮ LIỆU HOTEL MANAGEMENT
-- (Chạy sau file 1_CreateDB.sql)
-- ==============================================================================
USE HotelManagement;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 1. ThamSo
INSERT INTO ThamSo (TenThamSo, GiaTri, MoTa) VALUES
('TY_LE_VAT', 10.00, N'Thuế VAT dịch vụ lưu trú (%)'),
('TIEN_MOI_DIEM', 50000.00, N'Số tiền thanh toán để tích lũy 1 điểm'),
('GIA_TRI_DIEM', 1000.00, N'1 điểm quy đổi thành bao nhiêu đồng'),
('NGUONG_TON_KHO', 15.00, N'Ngưỡng cảnh báo vật tư sắp hết trong kho');

-- 2. LoaiPhong (7 dòng)
SET IDENTITY_INSERT LoaiPhong ON;
INSERT INTO LoaiPhong (MaLoaiPhong, TenLoaiPhong, GiaTheoDem, GiaTheoGio, SoNguoiToiDa, MoTa, TrangThai) VALUES
(1, N'Standard Single', 500000.00, 150000.00, 1, N'Phòng tiêu chuẩn 1 giường đơn, đầy đủ tiện nghi cơ bản', 'HOAT_DONG'),
(2, N'Standard Double', 700000.00, 200000.00, 2, N'Phòng tiêu chuẩn 1 giường đôi lớn, cửa sổ thoáng', 'HOAT_DONG'),
(3, N'Superior Twin', 900000.00, 250000.00, 2, N'Phòng cao cấp 2 giường đơn, view thành phố', 'HOAT_DONG'),
(4, N'Deluxe King', 1300000.00, 350000.00, 2, N'Phòng hạng sang giường King, bồn tắm đứng & ban công', 'HOAT_DONG'),
(5, N'Executive Suite', 2000000.00, 500000.00, 3, N'Phòng Suite có phòng khách riêng và minibar miễn phí trà/cà phê', 'HOAT_DONG'),
(6, N'Family Suite', 2500000.00, 600000.00, 4, N'Phòng gia đình 2 giường đôi lớn dành cho 4 người', 'HOAT_DONG'),
(7, N'Presidential Old Wing', 4500000.00, 1000000.00, 4, N'Hạng phòng cánh cũ đang ngừng kinh doanh để cải tạo', 'NGUNG_HOAT_DONG');
SET IDENTITY_INSERT LoaiPhong OFF;

-- 3. Phong (18 phòng: TRONG, DA_DAT, DANG_THUE, BAO_TRI, NGUNG_HOAT_DONG)
SET IDENTITY_INSERT Phong ON;
INSERT INTO Phong (MaPhong, SoPhong, Tang, MaLoaiPhong, TrangThai, GhiChu) VALUES
(1, '101', 1, 1, 'TRONG', N'Gần khu vực sảnh lễ tân'),
(2, '102', 1, 1, 'TRONG', N'Phòng yên tĩnh'),
(3, '103', 1, 2, 'DANG_THUE', N'Khách đang lưu trú'),
(4, '104', 1, 2, 'TRONG', N'Đã dọn sạch'),
(5, '201', 2, 2, 'DA_DAT', N'Khách đặt trước nhận phòng hôm nay'),
(6, '202', 2, 3, 'TRONG', N'View công viên'),
(7, '203', 2, 3, 'DANG_THUE', N'Khách công tác đang ở'),
(8, '204', 2, 3, 'BAO_TRI', N'Bảo trì máy lạnh định kỳ'),
(9, '301', 3, 4, 'TRONG', N'Ban công hướng Đông'),
(10, '302', 3, 4, 'DANG_THUE', N'Khách lưu trú 3 đêm'),
(11, '303', 3, 4, 'DA_DAT', N'Đã cọc trước'),
(12, '304', 3, 4, 'TRONG', N'Phòng sạch sẵn sàng đón khách'),
(13, '401', 4, 5, 'TRONG', N'Executive view toàn cảnh'),
(14, '402', 4, 5, 'DANG_THUE', N'Khách VIP đang lưu trú'),
(15, '403', 4, 6, 'TRONG', N'Phòng gia đình tầng 4'),
(16, '501', 5, 6, 'DA_DAT', N'Gia đình đặt cuối tuần'),
(17, '502', 5, 5, 'TRONG', N'Phòng tầng cao yên tĩnh'),
(18, '503', 5, 7, 'NGUNG_HOAT_DONG', N'Khu vực đang sửa chữa nâng cấp');
SET IDENTITY_INSERT Phong OFF;

-- 4. DichVu (12 dòng: DICH_VU & MINIBAR)
SET IDENTITY_INSERT DichVu ON;
INSERT INTO DichVu (MaDV, TenDV, LoaiDV, DonViTinh, DonGia, TrangThai) VALUES
(1, N'Ăn sáng Buffet tại nhà hàng', 'DICH_VU', N'Suất', 180000.00, 'DANG_KINH_DOANH'),
(2, N'Giặt ủi nhanh trong ngày', 'DICH_VU', N'Kg', 60000.00, 'DANG_KINH_DOANH'),
(3, N'Đưa đón sân bay 4 chỗ', 'DICH_VU', N'Chuyến', 350000.00, 'DANG_KINH_DOANH'),
(4, N'Spa & Massage thư giãn 60 phút', 'DICH_VU', N'Lượt', 450000.00, 'DANG_KINH_DOANH'),
(5, N'Thuê xe máy theo ngày', 'DICH_VU', N'Ngày', 150000.00, 'DANG_KINH_DOANH'),
(6, N'Phụ thu trả phòng muộn (mỗi giờ)', 'DICH_VU', N'Giờ', 100000.00, 'DANG_KINH_DOANH'),
(7, N'Nước suối Lavie 500ml (Minibar)', 'MINIBAR', N'Chai', 20000.00, 'DANG_KINH_DOANH'),
(8, N'Nước ngọt Coca-Cola 320ml (Minibar)', 'MINIBAR', N'Lon', 30000.00, 'DANG_KINH_DOANH'),
(9, N'Bia Tiger lon 330ml (Minibar)', 'MINIBAR', N'Lon', 45000.00, 'DANG_KINH_DOANH'),
(10, N'Snack khoai tây Lay''s (Minibar)', 'MINIBAR', N'Gói', 35000.00, 'DANG_KINH_DOANH'),
(11, N'Cà phê sữa đá pha máy', 'MINIBAR', N'Ly', 55000.00, 'DANG_KINH_DOANH'),
(12, N'Thuê hội trường nhỏ (Ngừng phục vụ)', 'DICH_VU', N'Buổi', 1200000.00, 'NGUNG_KINH_DOANH');
SET IDENTITY_INSERT DichVu OFF;

-- 5. NhaCungCap (6 dòng)
SET IDENTITY_INSERT NhaCungCap ON;
INSERT INTO NhaCungCap (MaNCC, TenNCC, SoDienThoai, Email, DiaChi, TrangThai) VALUES
(1, N'Công ty TNHH Tiện Nghi Khách Sạn Việt', '02838112233', 'sales@amenitiesviet.vn', N'Quận Tân Bình, TP HCM', 'DANG_HOP_TAC'),
(2, N'Công ty CP Đồ Uống & Minibar Sài Gòn', '02839445566', 'order@minibarsg.vn', N'Quận 1, TP HCM', 'DANG_HOP_TAC'),
(3, N'Công ty TNHH Dệt May & Khăn Bông Phương Nam', '02837667788', 'info@khanbongpn.vn', N'Bình Dương', 'DANG_HOP_TAC'),
(4, N'Công ty TNHH Hóa Mỹ Phẩm CleanCare', '02836554433', 'cskh@cleancare.vn', N'Quận 7, TP HCM', 'DANG_HOP_TAC'),
(5, N'Công ty TNHH Thực Phẩm Sạch SunFood', '02835221199', 'contact@sunfood.vn', N'TP Thủ Đức, TP HCM', 'DANG_HOP_TAC'),
(6, N'Công ty TNHH Vật Tư Cũ Hoàn Mỹ', '02834119988', 'hoanmy@oldsupply.vn', N'Quận 12, TP HCM', 'NGUNG_HOP_TAC');
SET IDENTITY_INSERT NhaCungCap OFF;

-- 6. VatTu (12 dòng: đủ mức tồn còn nhiều / sắp hết / hết hàng / ngừng sử dụng)
SET IDENTITY_INSERT VatTu ON;
INSERT INTO VatTu (MaVT, MaNCC, TenVT, DonViTinh, DonGiaNhapThoaThuan, GiaNhap, SoLuongTon, TrangThai) VALUES
(1, 1, N'Bộ bàn chải & kem đánh răng cao cấp', N'Bộ', 6500.00, 6500.00, 240, 'DANG_SU_DUNG'),
(2, 1, N'Dép đi trong phòng khách sạn', N'Đôi', 12000.00, 12000.00, 150, 'DANG_SU_DUNG'),
(3, 1, N'Lược chải tóc & mũ trùm tắm', N'Bộ', 4500.00, 4500.00, 10, 'DANG_SU_DUNG'),
(4, 2, N'Nước suối Lavie 500ml (Thùng 24 chai)', N'Thùng', 95000.00, 95000.00, 32, 'DANG_SU_DUNG'),
(5, 2, N'Coca-Cola 320ml (Thùng 24 lon)', N'Thùng', 190000.00, 190000.00, 12, 'DANG_SU_DUNG'),
(6, 2, N'Bia Tiger 330ml (Thùng 24 lon)', N'Thùng', 340000.00, 340000.00, 0, 'DANG_SU_DUNG'),
(7, 3, N'Khăn tắm Cotton 100% trắng', N'Cái', 95000.00, 95000.00, 85, 'DANG_SU_DUNG'),
(8, 3, N'Ga trải giường King Size', N'Bộ', 380000.00, 380000.00, 22, 'DANG_SU_DUNG'),
(9, 4, N'Dầu gội & Sữa tắm tuýp 30ml', N'Tuýp', 5500.00, 5500.00, 320, 'DANG_SU_DUNG'),
(10, 4, N'Nước lau sàn & khử mùi phòng 5L', N'Can', 145000.00, 145000.00, 8, 'DANG_SU_DUNG'),
(11, 5, N'Trà túi lọc & Cà phê gói phòng nghỉ', N'Hộp', 48000.00, 48000.00, 45, 'DANG_SU_DUNG'),
(12, 6, N'Xà phòng cục loại cũ (Ngừng dùng)', N'Cục', 3000.00, 3000.00, 14, 'NGUNG_SU_DUNG');
SET IDENTITY_INSERT VatTu OFF;

-- 7. NhanVien (10 dòng: đủ 4 vai trò, mật khẩu đều là 123456)
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (MaNV, HoLot, Ten, GioiTinh, SoDienThoai, DiaChi, TenDangNhap, MatKhauHash, VaiTro, TrangThai) VALUES
(1, N'Nguyễn Văn', N'Quản', 'NAM', '0901234567', N'Quận 1, TP HCM', 'admin', 'hash_of_123456', 'ADMIN', 'HOAT_DONG'),
(2, N'Trần Thị', N'Bình', 'NU', '0912345678', N'Quận 3, TP HCM', 'quanly1', 'hash_of_123456', 'QUAN_LY', 'HOAT_DONG'),
(3, N'Lê Minh', N'Châu', 'NU', '0923456789', N'Quận 5, TP HCM', 'letan1', 'hash_of_123456', 'LE_TAN', 'HOAT_DONG'),
(4, N'Phạm Quốc', N'Dũng', 'NAM', '0934567890', N'Bình Thạnh, TP HCM', 'kho1', 'hash_of_123456', 'NHAN_VIEN_KHO', 'HOAT_DONG'),
(5, N'Võ Ngọc', N'Hân', 'NU', '0902345671', N'Quận 10, TP HCM', 'letan2', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'LE_TAN', 'HOAT_DONG'),
(6, N'Đặng Hoàng', N'Nam', 'NAM', '0903456782', N'Tân Bình, TP HCM', 'letan3', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'LE_TAN', 'HOAT_DONG'),
(7, N'Bùi Tuấn', N'Kiệt', 'NAM', '0904567893', N'Gò Vấp, TP HCM', 'letan4', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'LE_TAN', 'KHOA'),
(8, N'Hoàng Thu', N'Trang', 'NU', '0905678904', N'Phú Nhuận, TP HCM', 'kho2', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'NHAN_VIEN_KHO', 'HOAT_DONG'),
(9, N'Huỳnh Công', N'Minh', 'NAM', '0906789015', N'Quận 4, TP HCM', 'quanly2', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'QUAN_LY', 'HOAT_DONG'),
(10, N'Mai Phương', N'Thảo', 'NU', '0907890126', N'TP Thủ Đức, TP HCM', 'kho3', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'NHAN_VIEN_KHO', 'KHOA');
SET IDENTITY_INSERT NhanVien OFF;

-- 8. KhachHang (12 dòng: điểm khớp với GiaoDichDiem)
SET IDENTITY_INSERT KhachHang ON;
INSERT INTO KhachHang (MaKH, HoTen, SoDienThoai, CCCD, DiaChi, DiemTichLuy, TrangThai) VALUES
(1, N'Hoàng Vĩnh Khang', '0987654321', '079092001122', N'Quận 4, TP HCM', 1250, 'HOAT_DONG'),
(2, N'Nguyễn Mai Anh', '0976543210', '079195002233', N'Quận 10, TP HCM', 540, 'HOAT_DONG'),
(3, N'Lê Tấn Phát', '0911223344', '079088003344', N'Quận 5, TP HCM', 860, 'HOAT_DONG'),
(4, N'Trịnh Ngọc Lan', '0933445566', '079198004455', N'Tân Bình, TP HCM', 120, 'HOAT_DONG'),
(5, N'Phạm Quốc Bảo', '0988112233', '079090005566', N'Quận 1, TP HCM', 2100, 'HOAT_DONG'),
(6, N'Trần Minh Thư', '0977223344', '079194006677', N'Quận 3, TP HCM', 430, 'HOAT_DONG'),
(7, N'Nguyễn Hoàng Long', '0966334455', '079091007788', N'Bình Thạnh, TP HCM', 1050, 'HOAT_DONG'),
(8, N'Vũ Thảo Vy', '0955445566', '079199008899', N'Gò Vấp, TP HCM', 0, 'HOAT_DONG'),
(9, N'Đỗ Gia Hưng', '0944556677', '079087009900', N'Quận 7, TP HCM', 920, 'HOAT_DONG'),
(10, N'Bùi Thanh Hà', '0933667788', '079196001234', N'Phú Nhuận, TP HCM', 310, 'HOAT_DONG'),
(11, N'Võ Thị Tuyết Mai', '0906445577', '079185004567', N'Quận 12, TP HCM', 200, 'KHOA'),
(12, N'Đinh Xuân Trường', '0904667799', '079084007890', N'Quận 2, TP HCM', 0, 'KHOA');
SET IDENTITY_INSERT KhachHang OFF;

-- 9. DatPhong (12 dòng: khớp trạng thái phòng hiện tại!)
SET IDENTITY_INSERT DatPhong ON;
INSERT INTO DatPhong (MaDP, MaNV, MaKH, MaPhong, NgayDat, NgayNhanPhongDuKien, NgayTraPhongDuKien, NgayNhanPhongThucTe, NgayTraPhongThucTe, SoNguoi, TienCoc, TrangThai, GhiChu) VALUES
(1, 3, 1, 9, '2025-02-10 10:00:00', '2025-02-14 14:00:00', '2025-02-16 12:00:00', '2025-02-14 14:15:00', '2025-02-16 11:30:00', 2, 500000.00, 'DA_TRA_PHONG', N'Đặt phòng Valentine 2025'),
(2, 5, 2, 13, '2025-06-15 09:30:00', '2025-06-20 14:00:00', '2025-06-22 12:00:00', '2025-06-20 14:00:00', '2025-06-22 11:45:00', 2, 1000000.00, 'DA_TRA_PHONG', N'Khách nghỉ hè'),
(3, 3, 3, 15, '2025-11-18 11:00:00', '2025-11-22 14:00:00', '2025-11-24 12:00:00', '2025-11-22 14:30:00', '2025-11-24 12:00:00', 4, 1000000.00, 'DA_TRA_PHONG', N'Gia đình lưu trú cuối tuần'),
(4, 6, 5, 14, '2026-01-12 08:45:00', '2026-01-15 14:00:00', '2026-01-18 12:00:00', '2026-01-15 13:50:00', '2026-01-18 11:20:00', 2, 1500000.00, 'DA_TRA_PHONG', N'Khách công tác đầu năm'),
(5, 5, 6, 6, '2026-04-25 14:00:00', '2026-04-30 14:00:00', '2026-05-02 12:00:00', '2026-04-30 14:10:00', '2026-05-02 11:50:00', 2, 500000.00, 'DA_TRA_PHONG', N'Nghỉ lễ 30/4'),
(6, 3, 7, 1, '2026-08-10 16:00:00', '2026-08-12 14:00:00', '2026-08-14 12:00:00', NULL, NULL, 1, 200000.00, 'DA_HUY', N'Khách báo hủy trước ngày nhận phòng'),
(7, 3, 4, 3, '2026-12-01 10:00:00', '2026-12-02 14:00:00', '2026-12-04 12:00:00', '2026-12-02 14:05:00', NULL, 2, 300000.00, 'DANG_O', N'Phòng 103 đang lưu trú'),
(8, 5, 7, 7, '2026-12-01 13:20:00', '2026-12-02 14:00:00', '2026-12-05 12:00:00', '2026-12-02 14:20:00', NULL, 2, 500000.00, 'DANG_O', N'Phòng 203 khách công tác'),
(9, 6, 9, 10, '2026-11-30 09:00:00', '2026-12-01 14:00:00', '2026-12-04 12:00:00', '2026-12-01 14:00:00', NULL, 2, 1000000.00, 'DANG_O', N'Phòng 302 lưu trú 3 đêm'),
(10, 3, 5, 14, '2026-12-02 09:30:00', '2026-12-02 14:00:00', '2026-12-04 12:00:00', '2026-12-02 14:30:00', NULL, 2, 1000000.00, 'DANG_O', N'Phòng 402 khách VIP'),
(11, 5, 10, 5, '2026-12-02 15:00:00', '2026-12-03 14:00:00', '2026-12-05 12:00:00', NULL, NULL, 2, 300000.00, 'DA_DAT', N'Phòng 201 chờ check-in'),
(12, 6, 2, 11, '2026-12-02 16:40:00', '2026-12-03 14:00:00', '2026-12-06 12:00:00', NULL, NULL, 2, 500000.00, 'DA_DAT', N'Phòng 303 chờ check-in');
SET IDENTITY_INSERT DatPhong OFF;

-- 10. CTKhuyenMai (8 dòng: đủ 4 trạng thái & 2 loại)
SET IDENTITY_INSERT CTKhuyenMai ON;
INSERT INTO CTKhuyenMai (MaCTKM, TenCTKM, LoaiKhuyenMai, NgayBatDau, NgayKetThuc, MoTa, TrangThai) VALUES
(1, N'Ưu đãi đầu xuân 2025', 'LOAI_PHONG', '2025-01-15 00:00:00', '2025-02-28 23:59:59', N'Giảm giá phòng dịp đầu năm 2025', 'DA_KET_THUC'),
(2, N'Tri ân hóa đơn Hè 2025', 'HOA_DON', '2025-06-01 00:00:00', '2025-08-31 23:59:59', N'Giảm theo tổng hóa đơn lưu trú Hè 2025', 'DA_KET_THUC'),
(3, N'Ưu đãi nghỉ lễ 30/4 - 1/5/2026', 'LOAI_PHONG', '2026-04-20 00:00:00', '2026-05-05 23:59:59', N'Giảm giá hạng phòng Superior và Deluxe', 'DA_KET_THUC'),
(4, N'Khuyến mãi Thu 2026 (Đã hủy)', 'HOA_DON', '2026-09-01 00:00:00', '2026-09-30 23:59:59', N'Hủy do điều chỉnh chính sách giá', 'DA_HUY'),
(5, N'Siêu ưu đãi cuối năm 2026', 'LOAI_PHONG', '2026-11-15 00:00:00', '2026-12-20 23:59:59', N'Đang áp dụng giảm giá cho Deluxe & Executive Suite', 'DANG_HIEU_LUC'),
(6, N'Ưu đãi Hóa đơn Tháng Tri Ân 2026', 'HOA_DON', '2026-11-15 00:00:00', '2026-12-25 23:59:59', N'Đang áp dụng giảm trực tiếp trên hóa đơn đạt ngưỡng', 'DANG_HIEU_LUC'),
(7, N'Đón Giáng Sinh & Năm Mới 2027', 'LOAI_PHONG', '2026-12-21 00:00:00', '2027-01-05 23:59:59', N'Sắp diễn ra cuối tháng 12/2026', 'CHUA_BAT_DAU'),
(8, N'Ưu đãi Hóa đơn Tết Dương Lịch 2027', 'HOA_DON', '2026-12-26 00:00:00', '2027-01-10 23:59:59', N'Sắp diễn ra dịp năm mới', 'CHUA_BAT_DAU');
SET IDENTITY_INSERT CTKhuyenMai OFF;

-- 11. KMTheoLoaiPhong
INSERT INTO KMTheoLoaiPhong (MaCTKM, MaLoaiPhong, PhanTramGiamGia) VALUES
(1, 3, 10.00),
(1, 4, 15.00),
(3, 3, 10.00),
(3, 4, 12.00),
(5, 4, 10.00),
(5, 5, 15.00),
(5, 6, 12.00),
(7, 5, 15.00),
(7, 6, 15.00);

-- 12. KMTheoHoaDon
INSERT INTO KMTheoHoaDon (MaCTKM, MucHoaDonToiThieu, SoTienGiam) VALUES
(2, 1500000.00, 100000.00),
(2, 3000000.00, 250000.00),
(4, 2000000.00, 150000.00),
(6, 1500000.00, 100000.00),
(6, 3000000.00, 250000.00),
(6, 5000000.00, 500000.00),
(8, 2000000.00, 200000.00),
(8, 4000000.00, 450000.00);

-- 13. PhieuNhap (12 dòng 2025-2026)
SET IDENTITY_INSERT PhieuNhap ON;
INSERT INTO PhieuNhap (MaPN, MaNCC, MaNV, MaNVXacNhan, NgayNhap, NgayXacNhan, TongTien, TrangThai, GhiChu) VALUES
(1, 1, 4, 2, '2025-01-15 09:00:00', '2025-01-15 14:00:00', 3360000.00, 'DA_XAC_NHAN', N'Nhập đồ amenities đầu năm 2025'),
(2, 2, 4, 2, '2025-03-10 10:00:00', '2025-03-10 15:00:00', 4750000.00, 'DA_XAC_NHAN', N'Nhập nước suối & nước ngọt minibar Q1'),
(3, 3, 8, 9, '2025-05-20 08:30:00', '2025-05-20 16:00:00', 11400000.00, 'DA_XAC_NHAN', N'Nhập khăn tắm & ga giường Q2'),
(4, 4, 4, 2, '2025-08-12 09:15:00', '2025-08-12 14:30:00', 2920000.00, 'DA_XAC_NHAN', N'Nhập hóa mỹ phẩm buồng phòng'),
(5, 5, 8, 2, '2025-11-05 09:00:00', '2025-11-05 13:45:00', 1920000.00, 'DA_XAC_NHAN', N'Nhập trà & cà phê phòng nghỉ'),
(6, 1, 4, 2, '2026-01-20 08:45:00', '2026-01-20 14:00:00', 2760000.00, 'DA_XAC_NHAN', N'Nhập bổ sung amenities đầu 2026'),
(7, 2, 8, 9, '2026-04-10 10:15:00', '2026-04-10 16:00:00', 5500000.00, 'DA_XAC_NHAN', N'Nhập nước & bia phục vụ lễ 30/4'),
(8, 3, 4, 2, '2026-07-14 09:00:00', '2026-07-14 15:30:00', 7600000.00, 'DA_XAC_NHAN', N'Thay mới bộ ga giường Q3/2026'),
(9, 4, 8, NULL, '2026-09-18 11:00:00', NULL, 2900000.00, 'DA_HUY', N'Hủy do giao sai quy cách'),
(10, 5, 4, 2, '2026-10-25 09:30:00', '2026-10-25 14:15:00', 2400000.00, 'DA_XAC_NHAN', N'Nhập trà & cà phê Q4/2026'),
(11, 2, 8, NULL, '2026-12-01 09:00:00', NULL, 6800000.00, 'CHO_XAC_NHAN', N'Chờ duyệt nhập bổ sung bia Tiger (đang hết)'),
(12, 1, 4, NULL, '2026-12-02 10:30:00', NULL, 900000.00, 'CHO_XAC_NHAN', N'Chờ duyệt nhập lược & mũ trùm tắm');
SET IDENTITY_INSERT PhieuNhap OFF;

-- 14. ChiTietPhieuNhap
INSERT INTO ChiTietPhieuNhap (MaPN, MaVT, SoLuong, DonGiaNhap, ThanhTien) VALUES
(1, 1, 240, 6500.00, 1560000.00),
(1, 2, 150, 12000.00, 1800000.00),
(2, 4, 30, 95000.00, 2850000.00),
(2, 5, 10, 190000.00, 1900000.00),
(3, 7, 80, 95000.00, 7600000.00),
(3, 8, 10, 380000.00, 3800000.00),
(4, 9, 320, 5500.00, 1760000.00),
(4, 10, 8, 145000.00, 1160000.00),
(5, 11, 40, 48000.00, 1920000.00),
(6, 1, 240, 6500.00, 1560000.00),
(6, 2, 100, 12000.00, 1200000.00),
(7, 4, 20, 95000.00, 1900000.00),
(7, 5, 10, 190000.00, 1900000.00),
(7, 6, 5, 340000.00, 1700000.00),
(8, 8, 20, 380000.00, 7600000.00),
(9, 10, 20, 145000.00, 2900000.00),
(10, 11, 50, 480000.00 / 10, 2400000.00),
(11, 6, 20, 340000.00, 6800000.00),
(12, 3, 200, 4500.00, 900000.00);

-- 15. HoaDon (14 dòng trải đều 2025-2026)
SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon (MaHD, MaDP, MaNV, MaKH, MaCTKMDonHang, NgayLap, TamTinh, TienGiamDonHang, DiemSuDung, TienGiamDiem, DiemDuocCong, TyLeVAT, TienVAT, TienCocDaTru, TongThanhToan, PhuongThucThanhToan, TrangThai) VALUES
(1, 1, 3, 1, NULL, '2025-02-16 11:30:00', 2660000.00, 0.00, 0, 0.00, 58, 10.00, 266000.00, 500000.00, 2426000.00, 'CHUYEN_KHOAN', 'HOAN_TAT'),
(2, NULL, 5, 3, NULL, '2025-04-12 12:00:00', 1080000.00, 0.00, 0, 0.00, 23, 10.00, 108000.00, 0.00, 1188000.00, 'TIEN_MAT', 'HOAN_TAT'),
(3, 2, 5, 2, 2, '2025-06-22 11:45:00', 4810000.00, 250000.00, 0, 0.00, 100, 10.00, 456000.00, 1000000.00, 4016000.00, 'THE', 'HOAN_TAT'),
(4, NULL, 6, NULL, NULL, '2025-09-05 15:20:00', 810000.00, 0.00, 0, 0.00, 0, 10.00, 81000.00, 0.00, 891000.00, 'TIEN_MAT', 'HOAN_TAT'),
(5, 3, 3, 3, NULL, '2025-11-24 12:00:00', 5530000.00, 0.00, 500, 500000.00, 110, 10.00, 503000.00, 1000000.00, 4533000.00, 'CHUYEN_KHOAN', 'HOAN_TAT'),
(6, 4, 6, 5, NULL, '2026-01-18 11:20:00', 6760000.00, 0.00, 0, 0.00, 148, 10.00, 676000.00, 1500000.00, 5936000.00, 'THE', 'HOAN_TAT'),
(7, NULL, 3, 4, NULL, '2026-02-20 11:00:00', 1500000.00, 0.00, 0, 0.00, 33, 10.00, 150000.00, 0.00, 1650000.00, 'TIEN_MAT', 'HOAN_TAT'),
(8, 5, 5, 6, NULL, '2026-05-02 11:50:00', 2130000.00, 0.00, 0, 0.00, 46, 10.00, 213000.00, 500000.00, 1843000.00, 'CHUYEN_KHOAN', 'HOAN_TAT'),
(9, NULL, 6, 7, NULL, '2026-07-10 10:15:00', 2600000.00, 0.00, 0, 0.00, 57, 10.00, 260000.00, 0.00, 2860000.00, 'TIEN_MAT', 'DA_HUY'),
(10, NULL, 3, 9, NULL, '2026-08-18 11:40:00', 2780000.00, 0.00, 0, 0.00, 61, 10.00, 278000.00, 0.00, 3058000.00, 'THE', 'HOAN_TAT'),
(11, NULL, 5, 1, NULL, '2026-10-03 12:10:00', 3000000.00, 0.00, 0, 0.00, 66, 10.00, 300000.00, 0.00, 3300000.00, 'CHUYEN_KHOAN', 'HOAN_TAT'),
(12, NULL, 3, 10, 6, '2026-11-22 11:15:00', 3200000.00, 250000.00, 0, 0.00, 64, 10.00, 295000.00, 0.00, 3245000.00, 'THE', 'HOAN_TAT'),
(13, NULL, 6, 7, 6, '2026-11-29 10:50:00', 1800000.00, 100000.00, 0, 0.00, 37, 10.00, 170000.00, 0.00, 1870000.00, 'TIEN_MAT', 'HOAN_TAT'),
(14, NULL, 3, 5, 6, '2026-12-02 11:30:00', 5150000.00, 500000.00, 0, 0.00, 102, 10.00, 465000.00, 0.00, 5115000.00, 'CHUYEN_KHOAN', 'HOAN_TAT');
SET IDENTITY_INSERT HoaDon OFF;

-- 16. ChiTietHoaDon
INSERT INTO ChiTietHoaDon (MaHD, LoaiMuc, MaPhong, MaDV, MaCTKM, TenMuc, SoLuong, DonGia, GiamGia, ThanhTien) VALUES
(1, 'TIEN_PHONG', 9, NULL, 1, N'Phòng 301 - Deluxe King (đêm)', 2, 1300000.00, 390000.00, 2210000.00),
(1, 'DICH_VU', NULL, 4, NULL, N'Spa & Massage thư giãn 60 phút', 1, 450000.00, 0.00, 450000.00),
(2, 'TIEN_PHONG', 1, NULL, NULL, N'Phòng 101 - Standard Single (đêm)', 2, 500000.00, 0.00, 1000000.00),
(2, 'DICH_VU', NULL, 7, NULL, N'Nước suối Lavie 500ml (Minibar)', 4, 20000.00, 0.00, 80000.00),
(3, 'TIEN_PHONG', 13, NULL, NULL, N'Phòng 401 - Executive Suite (đêm)', 2, 2000000.00, 0.00, 4000000.00),
(3, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 4, 180000.00, 0.00, 720000.00),
(3, 'DICH_VU', NULL, 9, NULL, N'Bia Tiger lon 330ml (Minibar)', 2, 45000.00, 0.00, 90000.00),
(4, 'TIEN_PHONG', 4, NULL, NULL, N'Phòng 104 - Standard Double (đêm)', 1, 700000.00, 0.00, 700000.00),
(4, 'DICH_VU', NULL, 11, NULL, N'Cà phê sữa đá pha máy', 2, 55000.00, 0.00, 110000.00),
(5, 'TIEN_PHONG', 15, NULL, NULL, N'Phòng 403 - Family Suite (đêm)', 2, 2500000.00, 0.00, 5000000.00),
(5, 'DICH_VU', NULL, 3, NULL, N'Đưa đón sân bay 4 chỗ', 1, 350000.00, 0.00, 350000.00),
(5, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 1, 180000.00, 0.00, 180000.00),
(6, 'TIEN_PHONG', 14, NULL, NULL, N'Phòng 402 - Executive Suite (đêm)', 3, 2000000.00, 0.00, 6000000.00),
(6, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 2, 180000.00, 0.00, 360000.00),
(6, 'DICH_VU', NULL, 2, NULL, N'Giặt ủi nhanh trong ngày', 2, 60000.00, 0.00, 120000.00),
(6, 'DICH_VU', NULL, 6, NULL, N'Phụ thu trả phòng muộn (mỗi giờ)', 2, 100000.00, 0.00, 200000.00),
(6, 'DICH_VU', NULL, 7, NULL, N'Nước suối Lavie 500ml (Minibar)', 4, 20000.00, 0.00, 80000.00),
(7, 'TIEN_PHONG', 2, NULL, NULL, N'Phòng 102 - Standard Single (đêm)', 3, 500000.00, 0.00, 1500000.00),
(8, 'TIEN_PHONG', 6, NULL, 3, N'Phòng 202 - Superior Twin (đêm)', 2, 900000.00, 180000.00, 1620000.00),
(8, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 2, 180000.00, 0.00, 360000.00),
(8, 'DICH_VU', NULL, 5, NULL, N'Thuê xe máy theo ngày', 1, 150000.00, 0.00, 150000.00),
(9, 'TIEN_PHONG', 12, NULL, NULL, N'Phòng 304 - Deluxe King (đêm)', 2, 1300000.00, 0.00, 2600000.00),
(10, 'TIEN_PHONG', 12, NULL, NULL, N'Phòng 304 - Deluxe King (đêm)', 2, 1300000.00, 0.00, 2600000.00),
(10, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 1, 180000.00, 0.00, 180000.00),
(11, 'TIEN_PHONG', 17, NULL, NULL, N'Phòng 502 - Executive Suite (đêm)', 1, 2000000.00, 0.00, 2000000.00),
(11, 'TIEN_PHONG', 4, NULL, NULL, N'Phòng 104 - Standard Double (đêm)', 1, 700000.00, 0.00, 700000.00),
(11, 'DICH_VU', NULL, 8, NULL, N'Nước ngọt Coca-Cola 320ml (Minibar)', 10, 30000.00, 0.00, 300000.00),
(12, 'TIEN_PHONG', 9, NULL, 5, N'Phòng 301 - Deluxe King (đêm)', 2, 1300000.00, 260000.00, 2340000.00),
(12, 'DICH_VU', NULL, 4, NULL, N'Spa & Massage thư giãn 60 phút', 1, 450000.00, 0.00, 450000.00),
(12, 'DICH_VU', NULL, 1, NULL, N'Ăn sáng Buffet tại nhà hàng', 2, 180000.00, 0.00, 360000.00),
(12, 'DICH_VU', NULL, 10, NULL, N'Snack khoai tây Lay''s (Minibar)', 1, 35000.00, 0.00, 35000.00),
(12, 'DICH_VU', NULL, 7, NULL, N'Nước suối Lavie 500ml (Minibar)', 1, 15000.00, 0.00, 15000.00),
(13, 'TIEN_PHONG', 6, NULL, NULL, N'Phòng 202 - Superior Twin (đêm)', 2, 900000.00, 0.00, 1800000.00),
(14, 'TIEN_PHONG', 13, NULL, 5, N'Phòng 401 - Executive Suite (đêm)', 3, 2000000.00, 900000.00, 5100000.00),
(14, 'DICH_VU', NULL, 11, NULL, N'Cà phê sữa đá pha máy', 1, 50000.00, 0.00, 50000.00);

-- 17. GiaoDichDiem (Khớp 100% với DiemTichLuy của từng KhachHang)
INSERT INTO GiaoDichDiem (MaKH, MaHD, MaNV, LoaiGiaoDich, SoDiemThayDoi, DiemTruoc, DiemSau, ThoiGian, GhiChu) VALUES
(1, NULL, 2, 'DIEU_CHINH', 1126, 0, 1126, '2025-01-05 09:00:00', N'Điểm thành viên thân thiết khởi đầu'),
(1, 1, 3, 'CONG', 58, 1126, 1184, '2025-02-16 11:30:00', N'Cộng điểm thanh toán hóa đơn #1'),
(1, 11, 5, 'CONG', 66, 1184, 1250, '2026-10-03 12:10:00', N'Cộng điểm thanh toán hóa đơn #11'),
(2, NULL, 2, 'DIEU_CHINH', 440, 0, 440, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(2, 3, 5, 'CONG', 100, 440, 540, '2025-06-22 11:45:00', N'Cộng điểm thanh toán hóa đơn #3'),
(3, NULL, 2, 'DIEU_CHINH', 1227, 0, 1227, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(3, 2, 5, 'CONG', 23, 1227, 1250, '2025-04-12 12:00:00', N'Cộng điểm thanh toán hóa đơn #2'),
(3, 5, 3, 'SU_DUNG', -500, 1250, 750, '2025-11-24 12:00:00', N'Sử dụng điểm thanh toán hóa đơn #5'),
(3, 5, 3, 'CONG', 110, 750, 860, '2025-11-24 12:00:00', N'Cộng điểm thanh toán hóa đơn #5'),
(4, NULL, 2, 'DIEU_CHINH', 87, 0, 87, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(4, 7, 3, 'CONG', 33, 87, 120, '2026-02-20 11:00:00', N'Cộng điểm thanh toán hóa đơn #7'),
(5, NULL, 2, 'DIEU_CHINH', 1850, 0, 1850, '2025-01-05 09:00:00', N'Điểm khách VIP khởi đầu'),
(5, 6, 6, 'CONG', 148, 1850, 1998, '2026-01-18 11:20:00', N'Cộng điểm thanh toán hóa đơn #6'),
(5, 14, 3, 'CONG', 102, 1998, 2100, '2026-12-02 11:30:00', N'Cộng điểm thanh toán hóa đơn #14'),
(6, NULL, 2, 'DIEU_CHINH', 384, 0, 384, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(6, 8, 5, 'CONG', 46, 384, 430, '2026-05-02 11:50:00', N'Cộng điểm thanh toán hóa đơn #8'),
(7, NULL, 2, 'DIEU_CHINH', 1013, 0, 1013, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(7, 9, 6, 'CONG', 57, 1013, 1070, '2026-07-10 10:15:00', N'Cộng điểm thanh toán hóa đơn #9'),
(7, 9, 6, 'DIEU_CHINH', -57, 1070, 1013, '2026-07-10 10:40:00', N'Thu hồi điểm cộng do hủy hóa đơn #9'),
(7, 13, 6, 'CONG', 37, 1013, 1050, '2026-11-29 10:50:00', N'Cộng điểm thanh toán hóa đơn #13'),
(9, NULL, 2, 'DIEU_CHINH', 859, 0, 859, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(9, 10, 3, 'CONG', 61, 859, 920, '2026-08-18 11:40:00', N'Cộng điểm thanh toán hóa đơn #10'),
(10, NULL, 2, 'DIEU_CHINH', 246, 0, 246, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu'),
(10, 12, 3, 'CONG', 64, 246, 310, '2026-11-22 11:15:00', N'Cộng điểm thanh toán hóa đơn #12'),
(11, NULL, 2, 'DIEU_CHINH', 200, 0, 200, '2025-01-05 09:00:00', N'Điểm thành viên khởi đầu');
GO
