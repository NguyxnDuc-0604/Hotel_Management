using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class CTKhuyenMaiDAO
    {
        public List<CTKhuyenMaiDto> GetAll()
        {
            var list = new List<CTKhuyenMaiDto>();
            const string query = @"
                SELECT MaCTKM, TenCTKM, LoaiKhuyenMai, NgayBatDau, NgayKetThuc, MoTa, TrangThai, NgayTao, NgayCapNhat
                FROM CTKhuyenMai
                ORDER BY MaCTKM DESC";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CTKhuyenMaiDto
                {
                    MaCTKM = r.GetInt32(0),
                    TenCTKM = r.GetString(1),
                    LoaiKhuyenMai = r.GetString(2),
                    NgayBatDau = r.GetDateTime(3),
                    NgayKetThuc = r.GetDateTime(4),
                    MoTa = r.IsDBNull(5) ? null : r.GetString(5),
                    TrangThai = r.GetString(6),
                    NgayTao = r.GetDateTime(7),
                    NgayCapNhat = r.IsDBNull(8) ? null : r.GetDateTime(8)
                });
            }
            return list;
        }

        public List<KMTheoLoaiPhongDto> GetAllChiTietLoaiPhong()
        {
            var list = new List<KMTheoLoaiPhongDto>();
            const string query = @"
                SELECT km.MaCTKM, km.MaLoaiPhong, lp.TenLoaiPhong, lp.GiaTheoDem, km.PhanTramGiamGia
                FROM KMTheoLoaiPhong km
                INNER JOIN LoaiPhong lp ON km.MaLoaiPhong = lp.MaLoaiPhong
                ORDER BY km.MaCTKM, km.MaLoaiPhong";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new KMTheoLoaiPhongDto
                {
                    MaCTKM = r.GetInt32(0),
                    MaLoaiPhong = r.GetInt32(1),
                    TenLoaiPhong = r.GetString(2),
                    GiaTheoDem = r.GetDecimal(3),
                    PhanTramGiamGia = r.GetDecimal(4)
                });
            }
            return list;
        }

        public List<KMTheoHoaDonDto> GetAllChiTietHoaDon()
        {
            var list = new List<KMTheoHoaDonDto>();
            const string query = @"
                SELECT MaCTKM, MucHoaDonToiThieu, SoTienGiam
                FROM KMTheoHoaDon
                ORDER BY MaCTKM, MucHoaDonToiThieu";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new KMTheoHoaDonDto
                {
                    MaCTKM = r.GetInt32(0),
                    MucHoaDonToiThieu = r.GetDecimal(1),
                    SoTienGiam = r.GetDecimal(2)
                });
            }
            return list;
        }

        public int InsertFull(CTKhuyenMaiDto km, List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            const string qInsert = @"
                INSERT INTO CTKhuyenMai (TenCTKM, LoaiKhuyenMai, NgayBatDau, NgayKetThuc, MoTa, TrangThai)
                VALUES (@Ten, @Loai, @BatDau, @KetThuc, @MoTa, @TrangThai);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                int ma;
                using (var cmd = new SqlCommand(qInsert, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Ten", km.TenCTKM);
                    cmd.Parameters.AddWithValue("@Loai", km.LoaiKhuyenMai);
                    cmd.Parameters.AddWithValue("@BatDau", km.NgayBatDau);
                    cmd.Parameters.AddWithValue("@KetThuc", km.NgayKetThuc);
                    cmd.Parameters.AddWithValue("@MoTa", (object?)km.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TrangThai", km.TrangThai);
                    ma = (int)cmd.ExecuteScalar()!;
                }

                InsertDetails(conn, tran, ma, km.LoaiKhuyenMai, dsLP, dsHD);
                tran.Commit();
                return ma;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void UpdateFull(CTKhuyenMaiDto km, List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            const string qUpd = @"
                UPDATE CTKhuyenMai
                SET TenCTKM = @Ten, LoaiKhuyenMai = @Loai, NgayBatDau = @BatDau, NgayKetThuc = @KetThuc,
                    MoTa = @MoTa, TrangThai = @TrangThai, NgayCapNhat = GETDATE()
                WHERE MaCTKM = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qUpd, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Ma", km.MaCTKM);
                    cmd.Parameters.AddWithValue("@Ten", km.TenCTKM);
                    cmd.Parameters.AddWithValue("@Loai", km.LoaiKhuyenMai);
                    cmd.Parameters.AddWithValue("@BatDau", km.NgayBatDau);
                    cmd.Parameters.AddWithValue("@KetThuc", km.NgayKetThuc);
                    cmd.Parameters.AddWithValue("@MoTa", (object?)km.MoTa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TrangThai", km.TrangThai);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand("DELETE FROM KMTheoLoaiPhong WHERE MaCTKM = @Ma", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Ma", km.MaCTKM);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand("DELETE FROM KMTheoHoaDon WHERE MaCTKM = @Ma", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Ma", km.MaCTKM);
                    cmd.ExecuteNonQuery();
                }

                InsertDetails(conn, tran, km.MaCTKM, km.LoaiKhuyenMai, dsLP, dsHD);
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static void InsertDetails(SqlConnection conn, SqlTransaction tran, int maCTKM, string loai,
            List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            if (loai == "LOAI_PHONG")
            {
                const string qLP = "INSERT INTO KMTheoLoaiPhong (MaCTKM, MaLoaiPhong, PhanTramGiamGia) VALUES (@Ma, @LP, @PT)";
                foreach (var item in dsLP)
                {
                    using var cmd = new SqlCommand(qLP, conn, tran);
                    cmd.Parameters.AddWithValue("@Ma", maCTKM);
                    cmd.Parameters.AddWithValue("@LP", item.MaLoaiPhong);
                    cmd.Parameters.AddWithValue("@PT", item.PhanTramGiamGia);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                const string qHD = "INSERT INTO KMTheoHoaDon (MaCTKM, MucHoaDonToiThieu, SoTienGiam) VALUES (@Ma, @Muc, @Giam)";
                foreach (var item in dsHD)
                {
                    using var cmd = new SqlCommand(qHD, conn, tran);
                    cmd.Parameters.AddWithValue("@Ma", maCTKM);
                    cmd.Parameters.AddWithValue("@Muc", item.MucHoaDonToiThieu);
                    cmd.Parameters.AddWithValue("@Giam", item.SoTienGiam);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Cancel(int maCTKM)
        {
            const string query = @"
                UPDATE CTKhuyenMai SET TrangThai = 'DA_HUY', NgayCapNhat = GETDATE()
                WHERE MaCTKM = @Ma AND TrangThai <> 'DA_HUY'";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", maCTKM);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maCTKM)
        {
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM HoaDon WHERE MaCTKMDonHang = @Id)
                      OR EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaCTKM = @Id)
                    THEN 1 ELSE 0 END";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maCTKM);
            return (int)cmd.ExecuteScalar()! == 1;
        }

        public void Delete(int maCTKM)
        {
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                foreach (var sql in new[]
                {
                    "DELETE FROM KMTheoLoaiPhong WHERE MaCTKM = @Ma",
                    "DELETE FROM KMTheoHoaDon WHERE MaCTKM = @Ma",
                    "DELETE FROM CTKhuyenMai WHERE MaCTKM = @Ma"
                })
                {
                    using var cmd = new SqlCommand(sql, conn, tran);
                    cmd.Parameters.AddWithValue("@Ma", maCTKM);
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
