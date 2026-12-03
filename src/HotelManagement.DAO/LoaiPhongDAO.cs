using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class LoaiPhongDAO
    {
        public List<LoaiPhongDto> GetAll()
        {
            var list = new List<LoaiPhongDto>();
            const string query = @"
                SELECT MaLoaiPhong, TenLoaiPhong, GiaTheoDem, GiaTheoGio, SoNguoiToiDa, MoTa, TrangThai, NgayTao, NgayCapNhat
                FROM LoaiPhong
                ORDER BY MaLoaiPhong";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new LoaiPhongDto
                {
                    MaLoaiPhong = r.GetInt32(0),
                    TenLoaiPhong = r.GetString(1),
                    GiaTheoDem = r.GetDecimal(2),
                    GiaTheoGio = r.GetDecimal(3),
                    SoNguoiToiDa = r.GetInt32(4),
                    MoTa = r.IsDBNull(5) ? null : r.GetString(5),
                    TrangThai = r.GetString(6),
                    NgayTao = r.GetDateTime(7),
                    NgayCapNhat = r.IsDBNull(8) ? null : r.GetDateTime(8)
                });
            }
            return list;
        }

        public int Insert(LoaiPhongDto dto)
        {
            const string query = @"
                INSERT INTO LoaiPhong (TenLoaiPhong, GiaTheoDem, GiaTheoGio, SoNguoiToiDa, MoTa, TrangThai)
                VALUES (@Ten, @GiaDem, @GiaGio, @SoNguoi, @MoTa, 'HOAT_DONG');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ten", dto.TenLoaiPhong);
            cmd.Parameters.AddWithValue("@GiaDem", dto.GiaTheoDem);
            cmd.Parameters.AddWithValue("@GiaGio", dto.GiaTheoGio);
            cmd.Parameters.AddWithValue("@SoNguoi", dto.SoNguoiToiDa);
            cmd.Parameters.AddWithValue("@MoTa", (object?)dto.MoTa ?? DBNull.Value);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(LoaiPhongDto dto)
        {
            const string query = @"
                UPDATE LoaiPhong
                SET TenLoaiPhong = @Ten, GiaTheoDem = @GiaDem, GiaTheoGio = @GiaGio,
                    SoNguoiToiDa = @SoNguoi, MoTa = @MoTa, NgayCapNhat = GETDATE()
                WHERE MaLoaiPhong = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", dto.MaLoaiPhong);
            cmd.Parameters.AddWithValue("@Ten", dto.TenLoaiPhong);
            cmd.Parameters.AddWithValue("@GiaDem", dto.GiaTheoDem);
            cmd.Parameters.AddWithValue("@GiaGio", dto.GiaTheoGio);
            cmd.Parameters.AddWithValue("@SoNguoi", dto.SoNguoiToiDa);
            cmd.Parameters.AddWithValue("@MoTa", (object?)dto.MoTa ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE LoaiPhong
                SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaLoaiPhong = @Id AND TrangThai = @Current";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasPhong(int maLoaiPhong)
        {
            const string query = "SELECT COUNT(1) FROM Phong WHERE MaLoaiPhong = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maLoaiPhong);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM LoaiPhong WHERE MaLoaiPhong = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
