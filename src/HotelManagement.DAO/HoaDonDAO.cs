using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class HoaDonDAO
    {
        public List<HoaDonDto> GetAll()
        {
            var list = new List<HoaDonDto>();
            const string query = @"
                SELECT hd.MaHD, hd.MaDP, hd.MaNV, hd.MaKH, hd.MaCTKMDonHang, hd.NgayLap, hd.NgayCapNhat,
                       hd.TamTinh, hd.TienGiamDonHang, hd.DiemSuDung, hd.TienGiamDiem, hd.DiemDuocCong,
                       hd.TyLeVAT, hd.TienVAT, hd.TienCocDaTru, hd.TongThanhToan, hd.PhuongThucThanhToan, hd.TrangThai,
                       nv.HoLot + N' ' + nv.Ten AS TenNV, kh.HoTen AS TenKH, kh.SoDienThoai AS SoDienThoaiKH
                FROM HoaDon hd
                INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                ORDER BY hd.MaHD DESC";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new HoaDonDto
                {
                    MaHD = r.GetInt32(0),
                    MaDP = r.IsDBNull(1) ? null : r.GetInt32(1),
                    MaNV = r.GetInt32(2),
                    MaKH = r.IsDBNull(3) ? null : r.GetInt32(3),
                    MaCTKMDonHang = r.IsDBNull(4) ? null : r.GetInt32(4),
                    NgayLap = r.GetDateTime(5),
                    NgayCapNhat = r.IsDBNull(6) ? null : r.GetDateTime(6),
                    TamTinh = r.GetDecimal(7),
                    TienGiamDonHang = r.GetDecimal(8),
                    DiemSuDung = r.GetInt32(9),
                    TienGiamDiem = r.GetDecimal(10),
                    DiemDuocCong = r.GetInt32(11),
                    TyLeVAT = r.GetDecimal(12),
                    TienVAT = r.GetDecimal(13),
                    TienCocDaTru = r.GetDecimal(14),
                    TongThanhToan = r.GetDecimal(15),
                    PhuongThucThanhToan = r.IsDBNull(16) ? null : r.GetString(16),
                    TrangThai = r.GetString(17),
                    TenNV = r.GetString(18),
                    TenKH = r.IsDBNull(19) ? null : r.GetString(19),
                    SoDienThoaiKH = r.IsDBNull(20) ? null : r.GetString(20)
                });
            }
            return list;
        }

        public List<ChiTietHoaDonDto> GetAllChiTiet()
        {
            var list = new List<ChiTietHoaDonDto>();
            const string query = @"
                SELECT MaCTHD, MaHD, LoaiMuc, MaPhong, MaDV, MaCTKM, TenMuc, SoLuong, DonGia, GiamGia, ThanhTien
                FROM ChiTietHoaDon
                ORDER BY MaHD, MaCTHD";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ChiTietHoaDonDto
                {
                    MaCTHD = r.GetInt32(0),
                    MaHD = r.GetInt32(1),
                    LoaiMuc = r.GetString(2),
                    MaPhong = r.IsDBNull(3) ? null : r.GetInt32(3),
                    MaDV = r.IsDBNull(4) ? null : r.GetInt32(4),
                    MaCTKM = r.IsDBNull(5) ? null : r.GetInt32(5),
                    TenMuc = r.GetString(6),
                    SoLuong = r.GetInt32(7),
                    DonGia = r.GetDecimal(8),
                    GiamGia = r.GetDecimal(9),
                    ThanhTien = r.GetDecimal(10)
                });
            }
            return list;
        }

        public int InsertFull(HoaDonDto hd, List<ChiTietHoaDonDto> cts)
        {
            const string qCheckNv = "SELECT TrangThai, VaiTro FROM NhanVien WHERE MaNV = @MaNV";
            const string qLockKh = "SELECT TrangThai, DiemTichLuy FROM KhachHang WHERE MaKH = @MaKH";
            const string qHd = @"
                INSERT INTO HoaDon (MaDP, MaNV, MaKH, MaCTKMDonHang, NgayLap, TamTinh, TienGiamDonHang,
                                    DiemSuDung, TienGiamDiem, DiemDuocCong, TyLeVAT, TienVAT, TienCocDaTru,
                                    TongThanhToan, PhuongThucThanhToan, TrangThai)
                VALUES (@MaDP, @MaNV, @MaKH, @MaCTKMDonHang, GETDATE(), @TamTinh, @TienGiamDonHang,
                        @DiemSuDung, @TienGiamDiem, @DiemDuocCong, @TyLeVAT, @TienVAT, @TienCocDaTru,
                        @Tong, @PhuongThuc, 'HOAN_TAT');
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            const string qCt = @"
                INSERT INTO ChiTietHoaDon (MaHD, LoaiMuc, MaPhong, MaDV, MaCTKM, TenMuc, SoLuong, DonGia, GiamGia, ThanhTien)
                VALUES (@MaHD, @LoaiMuc, @MaPhong, @MaDV, @MaCTKM, @TenMuc, @SoLuong, @DonGia, @GiamGia, @ThanhTien)";
            const string qGdDiem = @"
                INSERT INTO GiaoDichDiem (MaKH, MaHD, MaNV, LoaiGiaoDich, SoDiemThayDoi, DiemTruoc, DiemSau, GhiChu)
                VALUES (@KH, @HD, @NV, @Loai, @ThayDoi, @Truoc, @Sau, @GhiChu)";
            const string qUpdKhDiem = @"
                UPDATE KhachHang SET DiemTichLuy = @DiemSau, NgayCapNhat = GETDATE() WHERE MaKH = @KH";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qCheckNv, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
                    using var r = cmd.ExecuteReader();
                    if (!r.Read()) throw new InvalidOperationException("Nhân viên lập hóa đơn không tồn tại.");
                    if (r.GetString(0) != "HOAT_DONG") throw new InvalidOperationException("Tài khoản nhân viên đã bị khóa.");
                    string vaiTro = r.GetString(1);
                    if (vaiTro != VaiTroConstants.LE_TAN && vaiTro != VaiTroConstants.QUAN_LY)
                        throw new InvalidOperationException("Tài khoản không có quyền lập hóa đơn thanh toán.");
                }

                int? diemTruocGD = null;
                if (hd.MaKH.HasValue)
                {
                    using var cmd = new SqlCommand(qLockKh, conn, tran);
                    cmd.Parameters.AddWithValue("@MaKH", hd.MaKH.Value);
                    using var r = cmd.ExecuteReader();
                    if (!r.Read()) throw new InvalidOperationException("Khách hàng không tồn tại.");
                    if (r.GetString(0) != "HOAT_DONG") throw new InvalidOperationException("Khách hàng đã bị khóa.");
                    int diemHienTai = r.GetInt32(1);
                    if (hd.DiemSuDung > diemHienTai)
                        throw new InvalidOperationException("Điểm sử dụng vượt quá số điểm hiện có.");
                    diemTruocGD = diemHienTai;
                }

                int maHD;
                using (var cmd = new SqlCommand(qHd, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaDP", (object?)hd.MaDP ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
                    cmd.Parameters.AddWithValue("@MaKH", (object?)hd.MaKH ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaCTKMDonHang", (object?)hd.MaCTKMDonHang ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TamTinh", hd.TamTinh);
                    cmd.Parameters.AddWithValue("@TienGiamDonHang", hd.TienGiamDonHang);
                    cmd.Parameters.AddWithValue("@DiemSuDung", hd.DiemSuDung);
                    cmd.Parameters.AddWithValue("@TienGiamDiem", hd.TienGiamDiem);
                    cmd.Parameters.AddWithValue("@DiemDuocCong", hd.DiemDuocCong);
                    cmd.Parameters.AddWithValue("@TyLeVAT", hd.TyLeVAT);
                    cmd.Parameters.AddWithValue("@TienVAT", hd.TienVAT);
                    cmd.Parameters.AddWithValue("@TienCocDaTru", hd.TienCocDaTru);
                    cmd.Parameters.AddWithValue("@Tong", hd.TongThanhToan);
                    cmd.Parameters.AddWithValue("@PhuongThuc", (object?)hd.PhuongThucThanhToan ?? DBNull.Value);
                    maHD = (int)cmd.ExecuteScalar()!;
                }

                var roomIdsToRelease = new HashSet<int>();
                foreach (var ct in cts)
                {
                    using var cmd = new SqlCommand(qCt, conn, tran);
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@LoaiMuc", ct.LoaiMuc);
                    cmd.Parameters.AddWithValue("@MaPhong", (object?)ct.MaPhong ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaDV", (object?)ct.MaDV ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaCTKM", (object?)ct.MaCTKM ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TenMuc", ct.TenMuc);
                    cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                    cmd.Parameters.AddWithValue("@DonGia", ct.DonGia);
                    cmd.Parameters.AddWithValue("@GiamGia", ct.GiamGia);
                    cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                    cmd.ExecuteNonQuery();

                    if (ct.MaPhong.HasValue) roomIdsToRelease.Add(ct.MaPhong.Value);
                }

                // Nếu thanh toán theo đặt phòng -> chuyển DatPhong = DA_TRA_PHONG và trả phòng về TRONG
                if (hd.MaDP.HasValue)
                {
                    using (var cmd = new SqlCommand(@"
                        UPDATE DatPhong
                        SET TrangThai = 'DA_TRA_PHONG', NgayTraPhongThucTe = GETDATE(), NgayCapNhat = GETDATE()
                        WHERE MaDP = @MaDP AND TrangThai IN ('DANG_O', 'DA_DAT')", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaDP", hd.MaDP.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (int maPhong in roomIdsToRelease)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE Phong SET TrangThai = 'TRONG', NgayCapNhat = GETDATE()
                        WHERE MaPhong = @MaPhong AND TrangThai IN ('DANG_THUE', 'DA_DAT')", conn, tran);
                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmd.ExecuteNonQuery();
                }

                if (hd.MaKH.HasValue && diemTruocGD.HasValue)
                {
                    int running = diemTruocGD.Value;
                    if (hd.DiemSuDung > 0)
                    {
                        int sauSuDung = running - hd.DiemSuDung;
                        using var cmd = new SqlCommand(qGdDiem, conn, tran);
                        cmd.Parameters.AddWithValue("@KH", hd.MaKH.Value);
                        cmd.Parameters.AddWithValue("@HD", maHD);
                        cmd.Parameters.AddWithValue("@NV", hd.MaNV);
                        cmd.Parameters.AddWithValue("@Loai", "SU_DUNG");
                        cmd.Parameters.AddWithValue("@ThayDoi", -hd.DiemSuDung);
                        cmd.Parameters.AddWithValue("@Truoc", running);
                        cmd.Parameters.AddWithValue("@Sau", sauSuDung);
                        cmd.Parameters.AddWithValue("@GhiChu", $"Sử dụng điểm thanh toán hóa đơn #{maHD}");
                        cmd.ExecuteNonQuery();
                        running = sauSuDung;
                    }

                    if (hd.DiemDuocCong > 0)
                    {
                        int sauCong = running + hd.DiemDuocCong;
                        using var cmd = new SqlCommand(qGdDiem, conn, tran);
                        cmd.Parameters.AddWithValue("@KH", hd.MaKH.Value);
                        cmd.Parameters.AddWithValue("@HD", maHD);
                        cmd.Parameters.AddWithValue("@NV", hd.MaNV);
                        cmd.Parameters.AddWithValue("@Loai", "CONG");
                        cmd.Parameters.AddWithValue("@ThayDoi", hd.DiemDuocCong);
                        cmd.Parameters.AddWithValue("@Truoc", running);
                        cmd.Parameters.AddWithValue("@Sau", sauCong);
                        cmd.Parameters.AddWithValue("@GhiChu", $"Cộng điểm thanh toán hóa đơn #{maHD}");
                        cmd.ExecuteNonQuery();
                        running = sauCong;
                    }

                    if (hd.DiemSuDung > 0 || hd.DiemDuocCong > 0)
                    {
                        using var cmd = new SqlCommand(qUpdKhDiem, conn, tran);
                        cmd.Parameters.AddWithValue("@DiemSau", running);
                        cmd.Parameters.AddWithValue("@KH", hd.MaKH.Value);
                        cmd.ExecuteNonQuery();
                    }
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

        public void Cancel(int maHD, int maNVHuy)
        {
            const string qGet = "SELECT TrangThai, MaKH, DiemSuDung, DiemDuocCong FROM HoaDon WHERE MaHD = @MaHD";
            const string qUpd = @"
                UPDATE HoaDon SET TrangThai = 'DA_HUY', NgayCapNhat = GETDATE()
                WHERE MaHD = @MaHD AND TrangThai = 'HOAN_TAT'";
            const string qKh = "SELECT DiemTichLuy FROM KhachHang WHERE MaKH = @MaKH";
            const string qGd = @"
                INSERT INTO GiaoDichDiem (MaKH, MaHD, MaNV, LoaiGiaoDich, SoDiemThayDoi, DiemTruoc, DiemSau, GhiChu)
                VALUES (@KH, @HD, @NV, @Loai, @ThayDoi, @Truoc, @Sau, @GhiChu)";
            const string qUpdKh = "UPDATE KhachHang SET DiemTichLuy = @Diem, NgayCapNhat = GETDATE() WHERE MaKH = @KH";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                string trangThai;
                int? maKH;
                int diemSuDung, diemCong;

                using (var cmd = new SqlCommand(qGet, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    using var r = cmd.ExecuteReader();
                    if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                    trangThai = r.GetString(0);
                    maKH = r.IsDBNull(1) ? null : r.GetInt32(1);
                    diemSuDung = r.GetInt32(2);
                    diemCong = r.GetInt32(3);
                }

                if (trangThai != "HOAN_TAT")
                    throw new InvalidOperationException("Chỉ có thể hủy hóa đơn đã hoàn tất.");

                using (var cmd = new SqlCommand(qUpd, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Trạng thái hóa đơn đã thay đổi.");
                }

                if (maKH.HasValue && (diemSuDung > 0 || diemCong > 0))
                {
                    int running;
                    using (var cmd = new SqlCommand(qKh, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH.Value);
                        running = (int)cmd.ExecuteScalar()!;
                    }

                    if (diemSuDung > 0)
                    {
                        int sau = running + diemSuDung;
                        using var cmd = new SqlCommand(qGd, conn, tran);
                        cmd.Parameters.AddWithValue("@KH", maKH.Value);
                        cmd.Parameters.AddWithValue("@HD", maHD);
                        cmd.Parameters.AddWithValue("@NV", maNVHuy);
                        cmd.Parameters.AddWithValue("@Loai", "HOAN_DIEM");
                        cmd.Parameters.AddWithValue("@ThayDoi", diemSuDung);
                        cmd.Parameters.AddWithValue("@Truoc", running);
                        cmd.Parameters.AddWithValue("@Sau", sau);
                        cmd.Parameters.AddWithValue("@GhiChu", $"Hoàn điểm đã sử dụng do hủy hóa đơn #{maHD}");
                        cmd.ExecuteNonQuery();
                        running = sau;
                    }

                    if (diemCong > 0)
                    {
                        int thuHoi = Math.Min(running, diemCong);
                        int sau = running - thuHoi;
                        if (thuHoi > 0)
                        {
                            using var cmd = new SqlCommand(qGd, conn, tran);
                            cmd.Parameters.AddWithValue("@KH", maKH.Value);
                            cmd.Parameters.AddWithValue("@HD", maHD);
                            cmd.Parameters.AddWithValue("@NV", maNVHuy);
                            cmd.Parameters.AddWithValue("@Loai", "DIEU_CHINH");
                            cmd.Parameters.AddWithValue("@ThayDoi", -thuHoi);
                            cmd.Parameters.AddWithValue("@Truoc", running);
                            cmd.Parameters.AddWithValue("@Sau", sau);
                            cmd.Parameters.AddWithValue("@GhiChu", $"Thu hồi điểm cộng do hủy hóa đơn #{maHD}");
                            cmd.ExecuteNonQuery();
                            running = sau;
                        }
                    }

                    using (var cmd = new SqlCommand(qUpdKh, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Diem", running);
                        cmd.Parameters.AddWithValue("@KH", maKH.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
