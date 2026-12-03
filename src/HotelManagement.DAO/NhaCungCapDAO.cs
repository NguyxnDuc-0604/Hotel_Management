using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class NhaCungCapDAO
    {
        public List<NhaCungCapDto> GetAll()
        {
            var list = new List<NhaCungCapDto>();
            const string query = @"
                SELECT MaNCC, TenNCC, SoDienThoai, Email, DiaChi, TrangThai, NgayTao, NgayCapNhat
                FROM NhaCungCap
                ORDER BY MaNCC";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new NhaCungCapDto
                {
                    MaNCC = r.GetInt32(0),
                    TenNCC = r.GetString(1),
                    SoDienThoai = r.IsDBNull(2) ? null : r.GetString(2),
                    Email = r.IsDBNull(3) ? null : r.GetString(3),
                    DiaChi = r.IsDBNull(4) ? null : r.GetString(4),
                    TrangThai = r.GetString(5),
                    NgayTao = r.GetDateTime(6),
                    NgayCapNhat = r.IsDBNull(7) ? null : r.GetDateTime(7)
                });
            }
            return list;
        }

        public int Insert(NhaCungCapDto ncc)
        {
            const string query = @"
                INSERT INTO NhaCungCap (TenNCC, SoDienThoai, Email, DiaChi, TrangThai)
                VALUES (@Ten, @SDT, @Email, @DiaChi, 'DANG_HOP_TAC');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ten", ncc.TenNCC);
            cmd.Parameters.AddWithValue("@SDT", (object?)ncc.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)ncc.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(NhaCungCapDto ncc)
        {
            const string query = @"
                UPDATE NhaCungCap
                SET TenNCC = @Ten, SoDienThoai = @SDT, Email = @Email, DiaChi = @DiaChi, NgayCapNhat = GETDATE()
                WHERE MaNCC = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", ncc.MaNCC);
            cmd.Parameters.AddWithValue("@Ten", ncc.TenNCC);
            cmd.Parameters.AddWithValue("@SDT", (object?)ncc.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)ncc.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE NhaCungCap SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaNCC = @Id AND TrangThai = @Current";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maNCC)
        {
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM VatTu WHERE MaNCC = @Id)
                      OR EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNCC = @Id)
                    THEN 1 ELSE 0 END";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maNCC);
            return (int)cmd.ExecuteScalar()! == 1;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM NhaCungCap WHERE MaNCC = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
