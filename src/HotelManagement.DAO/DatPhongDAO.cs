using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class DatPhongDAO
    {
        public List<DatPhongDto> GetAll()
        {
            var list = new List<DatPhongDto>();
            const string query = @"
                SELECT dp.MaDP, dp.MaNV, nv.HoLot + N' ' + nv.Ten AS TenNV,
                       dp.MaKH, kh.HoTen AS TenKH, kh.SoDienThoai,
                       dp.MaPhong, p.SoPhong, lp.MaLoaiPhong, lp.TenLoaiPhong, lp.GiaTheoDem,
                       dp.NgayDat, dp.NgayNhanPhongDuKien, dp.NgayTraPhongDuKien,
                       dp.NgayNhanPhongThucTe, dp.NgayTraPhongThucTe,
                       dp.SoNguoi, dp.TienCoc, dp.TrangThai, dp.GhiChu, dp.NgayCapNhat
                FROM DatPhong dp
                INNER JOIN NhanVien nv ON dp.MaNV = nv.MaNV
                INNER JOIN KhachHang kh ON dp.MaKH = kh.MaKH
                INNER JOIN Phong p ON dp.MaPhong = p.MaPhong
                INNER JOIN LoaiPhong lp ON p.MaLoaiPhong = lp.MaLoaiPhong
                ORDER BY dp.MaDP DESC";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DatPhongDto
                {
                    MaDP = r.GetInt32(0),
                    MaNV = r.GetInt32(1),
                    TenNV = r.GetString(2),
                    MaKH = r.GetInt32(3),
                    TenKH = r.GetString(4),
                    SoDienThoaiKH = r.IsDBNull(5) ? null : r.GetString(5),
                    MaPhong = r.GetInt32(6),
                    SoPhong = r.GetString(7),
                    MaLoaiPhong = r.GetInt32(8),
                    TenLoaiPhong = r.GetString(9),
                    GiaTheoDem = r.GetDecimal(10),
                    NgayDat = r.GetDateTime(11),
                    NgayNhanPhongDuKien = r.GetDateTime(12),
                    NgayTraPhongDuKien = r.GetDateTime(13),
                    NgayNhanPhongThucTe = r.IsDBNull(14) ? null : r.GetDateTime(14),
                    NgayTraPhongThucTe = r.IsDBNull(15) ? null : r.GetDateTime(15),
                    SoNguoi = r.GetInt32(16),
                    TienCoc = r.GetDecimal(17),
                    TrangThai = r.GetString(18),
                    GhiChu = r.IsDBNull(19) ? null : r.GetString(19),
                    NgayCapNhat = r.IsDBNull(20) ? null : r.GetDateTime(20)
                });
            }
            return list;
        }

        public int Insert(DatPhongDto dp, bool nhanPhongNgay)
        {
            string trangThaiDP = nhanPhongNgay ? "DANG_O" : "DA_DAT";
            string trangThaiPhong = nhanPhongNgay ? "DANG_THUE" : "DA_DAT";

            const string qCheckPhong = "SELECT TrangThai FROM Phong WHERE MaPhong = @MaPhong";
            const string qInsert = @"
                INSERT INTO DatPhong (MaNV, MaKH, MaPhong, NgayDat, NgayNhanPhongDuKien, NgayTraPhongDuKien,
                                      NgayNhanPhongThucTe, SoNguoi, TienCoc, TrangThai, GhiChu)
                VALUES (@MaNV, @MaKH, @MaPhong, GETDATE(), @NhanDK, @TraDK,
                        @NhanTT, @SoNguoi, @TienCoc, @TrangThai, @GhiChu);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            const string qUpdPhong = @"
                UPDATE Phong SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaPhong = @MaPhong AND TrangThai = 'TRONG'";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qCheckPhong, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPhong", dp.MaPhong);
                    var status = cmd.ExecuteScalar()?.ToString();
                    if (status != "TRONG")
                        throw new InvalidOperationException("Phòng không ở trạng thái TRỐNG, không thể đặt hoặc nhận phòng.");
                }

                int maDP;
                using (var cmd = new SqlCommand(qInsert, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaNV", dp.MaNV);
                    cmd.Parameters.AddWithValue("@MaKH", dp.MaKH);
                    cmd.Parameters.AddWithValue("@MaPhong", dp.MaPhong);
                    cmd.Parameters.AddWithValue("@NhanDK", dp.NgayNhanPhongDuKien);
                    cmd.Parameters.AddWithValue("@TraDK", dp.NgayTraPhongDuKien);
                    cmd.Parameters.AddWithValue("@NhanTT", nhanPhongNgay ? DateTime.Now : DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoNguoi", dp.SoNguoi);
                    cmd.Parameters.AddWithValue("@TienCoc", dp.TienCoc);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThaiDP);
                    cmd.Parameters.AddWithValue("@GhiChu", (object?)dp.GhiChu ?? DBNull.Value);
                    maDP = (int)cmd.ExecuteScalar()!;
                }

                using (var cmd = new SqlCommand(qUpdPhong, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPhong", dp.MaPhong);
                    cmd.Parameters.AddWithValue("@Next", trangThaiPhong);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Trạng thái phòng đã thay đổi. Vui lòng thử lại.");
                }

                tran.Commit();
                return maDP;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void CheckIn(int maDP, int maPhong)
        {
            const string qDP = @"
                UPDATE DatPhong
                SET TrangThai = 'DANG_O', NgayNhanPhongThucTe = GETDATE(), NgayCapNhat = GETDATE()
                WHERE MaDP = @MaDP AND TrangThai = 'DA_DAT'";
            const string qPhong = @"
                UPDATE Phong SET TrangThai = 'DANG_THUE', NgayCapNhat = GETDATE()
                WHERE MaPhong = @MaPhong AND TrangThai IN ('DA_DAT', 'TRONG')";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qDP, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaDP", maDP);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Phiếu đặt phòng không còn ở trạng thái CHỜ NHẬN (DA_DAT).");
                }
                using (var cmd = new SqlCommand(qPhong, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmd.ExecuteNonQuery();
                }
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void CancelBooking(int maDP, int maPhong)
        {
            const string qDP = @"
                UPDATE DatPhong
                SET TrangThai = 'DA_HUY', NgayCapNhat = GETDATE()
                WHERE MaDP = @MaDP AND TrangThai = 'DA_DAT'";
            const string qPhong = @"
                UPDATE Phong SET TrangThai = 'TRONG', NgayCapNhat = GETDATE()
                WHERE MaPhong = @MaPhong AND TrangThai = 'DA_DAT'";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qDP, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaDP", maDP);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Chỉ có thể hủy phiếu đặt phòng đang ở trạng thái ĐÃ ĐẶT.");
                }
                using (var cmd = new SqlCommand(qPhong, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmd.ExecuteNonQuery();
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
