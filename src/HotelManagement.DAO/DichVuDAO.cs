using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class DichVuDAO
    {
        public List<DichVuDto> GetAll()
        {
            var list = new List<DichVuDto>();
            const string query = @"
                SELECT MaDV, TenDV, LoaiDV, DonViTinh, DonGia, TrangThai, NgayTao, NgayCapNhat
                FROM DichVu
                ORDER BY MaDV";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DichVuDto
                {
                    MaDV = r.GetInt32(0),
                    TenDV = r.GetString(1),
                    LoaiDV = r.GetString(2),
                    DonViTinh = r.GetString(3),
                    DonGia = r.GetDecimal(4),
                    TrangThai = r.GetString(5),
                    NgayTao = r.GetDateTime(6),
                    NgayCapNhat = r.IsDBNull(7) ? null : r.GetDateTime(7)
                });
            }
            return list;
        }

        public int Insert(DichVuDto dv)
        {
            const string query = @"
                INSERT INTO DichVu (TenDV, LoaiDV, DonViTinh, DonGia, TrangThai)
                VALUES (@Ten, @Loai, @DVT, @DonGia, 'DANG_KINH_DOANH');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ten", dv.TenDV);
            cmd.Parameters.AddWithValue("@Loai", dv.LoaiDV);
            cmd.Parameters.AddWithValue("@DVT", dv.DonViTinh);
            cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(DichVuDto dv)
        {
            const string query = @"
                UPDATE DichVu
                SET TenDV = @Ten, LoaiDV = @Loai, DonViTinh = @DVT, DonGia = @DonGia, NgayCapNhat = GETDATE()
                WHERE MaDV = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", dv.MaDV);
            cmd.Parameters.AddWithValue("@Ten", dv.TenDV);
            cmd.Parameters.AddWithValue("@Loai", dv.LoaiDV);
            cmd.Parameters.AddWithValue("@DVT", dv.DonViTinh);
            cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE DichVu SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaDV = @Id AND TrangThai = @Current";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maDV)
        {
            const string query = "SELECT COUNT(1) FROM ChiTietHoaDon WHERE MaDV = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maDV);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM DichVu WHERE MaDV = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
