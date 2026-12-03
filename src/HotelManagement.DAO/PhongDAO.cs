using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class PhongDAO
    {
        public List<PhongDto> GetAll()
        {
            var list = new List<PhongDto>();
            const string query = @"
                SELECT p.MaPhong, p.SoPhong, p.Tang, p.MaLoaiPhong, lp.TenLoaiPhong,
                       lp.GiaTheoDem, lp.GiaTheoGio, lp.SoNguoiToiDa,
                       p.TrangThai, p.GhiChu, p.NgayTao, p.NgayCapNhat
                FROM Phong p
                INNER JOIN LoaiPhong lp ON p.MaLoaiPhong = lp.MaLoaiPhong
                ORDER BY p.Tang, p.SoPhong";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PhongDto
                {
                    MaPhong = r.GetInt32(0),
                    SoPhong = r.GetString(1),
                    Tang = r.GetInt32(2),
                    MaLoaiPhong = r.GetInt32(3),
                    TenLoaiPhong = r.GetString(4),
                    GiaTheoDem = r.GetDecimal(5),
                    GiaTheoGio = r.GetDecimal(6),
                    SoNguoiToiDa = r.GetInt32(7),
                    GiaSauGiam = r.GetDecimal(5),
                    TrangThai = r.GetString(8),
                    GhiChu = r.IsDBNull(9) ? null : r.GetString(9),
                    NgayTao = r.GetDateTime(10),
                    NgayCapNhat = r.IsDBNull(11) ? null : r.GetDateTime(11)
                });
            }
            return list;
        }

        public int Insert(PhongDto p)
        {
            const string query = @"
                INSERT INTO Phong (SoPhong, Tang, MaLoaiPhong, TrangThai, GhiChu)
                VALUES (@SoPhong, @Tang, @MaLoai, @TrangThai, @GhiChu);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SoPhong", p.SoPhong);
            cmd.Parameters.AddWithValue("@Tang", p.Tang);
            cmd.Parameters.AddWithValue("@MaLoai", p.MaLoaiPhong);
            cmd.Parameters.AddWithValue("@TrangThai", p.TrangThai);
            cmd.Parameters.AddWithValue("@GhiChu", (object?)p.GhiChu ?? DBNull.Value);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(PhongDto p)
        {
            const string query = @"
                UPDATE Phong
                SET SoPhong = @SoPhong, Tang = @Tang, MaLoaiPhong = @MaLoai,
                    GhiChu = @GhiChu, NgayCapNhat = GETDATE()
                WHERE MaPhong = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", p.MaPhong);
            cmd.Parameters.AddWithValue("@SoPhong", p.SoPhong);
            cmd.Parameters.AddWithValue("@Tang", p.Tang);
            cmd.Parameters.AddWithValue("@MaLoai", p.MaLoaiPhong);
            cmd.Parameters.AddWithValue("@GhiChu", (object?)p.GhiChu ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE Phong
                SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaPhong = @Id AND TrangThai = @Current";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maPhong)
        {
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM DatPhong WHERE MaPhong = @Id)
                      OR EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaPhong = @Id)
                    THEN 1 ELSE 0 END";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maPhong);
            return (int)cmd.ExecuteScalar()! == 1;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM Phong WHERE MaPhong = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
