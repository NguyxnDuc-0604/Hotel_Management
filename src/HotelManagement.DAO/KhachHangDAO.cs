using System.Data;
using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class KhachHangDAO
    {
        public List<KhachHangDto> GetAll()
        {
            var list = new List<KhachHangDto>();
            const string query = @"
                SELECT MaKH, HoTen, SoDienThoai, CCCD, DiaChi, DiemTichLuy, TrangThai, NgayTao, NgayCapNhat
                FROM KhachHang
                ORDER BY MaKH";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new KhachHangDto
                {
                    MaKH = r.GetInt32(0),
                    HoTen = r.GetString(1),
                    SoDienThoai = r.IsDBNull(2) ? null : r.GetString(2),
                    CCCD = r.IsDBNull(3) ? null : r.GetString(3),
                    DiaChi = r.IsDBNull(4) ? null : r.GetString(4),
                    DiemTichLuy = r.GetInt32(5),
                    TrangThai = r.GetString(6),
                    NgayTao = r.GetDateTime(7),
                    NgayCapNhat = r.IsDBNull(8) ? null : r.GetDateTime(8)
                });
            }
            return list;
        }

        public int Insert(KhachHangDto kh)
        {
            const string query = @"
                INSERT INTO KhachHang (HoTen, SoDienThoai, CCCD, DiaChi, DiemTichLuy, TrangThai)
                VALUES (@HoTen, @SDT, @CCCD, @DiaChi, 0, 'HOAT_DONG');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
            cmd.Parameters.AddWithValue("@SDT", (object?)kh.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CCCD", string.IsNullOrWhiteSpace(kh.CCCD) ? DBNull.Value : kh.CCCD);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(KhachHangDto kh)
        {
            const string query = @"
                UPDATE KhachHang
                SET HoTen = @HoTen, SoDienThoai = @SDT, CCCD = @CCCD, DiaChi = @DiaChi, NgayCapNhat = GETDATE()
                WHERE MaKH = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", kh.MaKH);
            cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
            cmd.Parameters.AddWithValue("@SDT", (object?)kh.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CCCD", string.IsNullOrWhiteSpace(kh.CCCD) ? DBNull.Value : kh.CCCD);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE KhachHang SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaKH = @Id AND TrangThai = @Current";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public DataTable GetPointTransactions()
        {
            const string query = @"
                SELECT gd.MaGDDiem, gd.MaKH, gd.MaHD, gd.LoaiGiaoDich, gd.SoDiemThayDoi,
                       gd.DiemTruoc, gd.DiemSau, gd.ThoiGian, gd.GhiChu,
                       ISNULL(nv.HoLot + N' ' + nv.Ten, N'Hệ thống') AS TenNV
                FROM GiaoDichDiem gd
                LEFT JOIN NhanVien nv ON gd.MaNV = nv.MaNV
                ORDER BY gd.ThoiGian DESC, gd.MaGDDiem DESC";

            var dt = new DataTable();
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var da = new SqlDataAdapter(query, conn);
            da.Fill(dt);
            return dt;
        }
    }
}
