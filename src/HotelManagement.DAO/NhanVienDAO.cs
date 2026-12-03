using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class NhanVienDAO
    {
        private static NhanVienDto MapRow(SqlDataReader r) => new()
        {
            MaNV = r.GetInt32(0),
            HoLot = r.GetString(1),
            Ten = r.GetString(2),
            GioiTinh = r.GetString(3),
            SoDienThoai = r.IsDBNull(4) ? null : r.GetString(4),
            DiaChi = r.IsDBNull(5) ? null : r.GetString(5),
            TenDangNhap = r.GetString(6),
            VaiTro = r.GetString(7),
            TrangThai = r.GetString(8),
            NgayTao = r.GetDateTime(9),
            NgayCapNhat = r.IsDBNull(10) ? null : r.GetDateTime(10)
        };

        public List<NhanVienDto> GetAll()
        {
            var list = new List<NhanVienDto>();
            const string query = @"
                SELECT MaNV, HoLot, Ten, GioiTinh, SoDienThoai, DiaChi, TenDangNhap, VaiTro, TrangThai, NgayTao, NgayCapNhat
                FROM NhanVien
                ORDER BY MaNV";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapRow(r));
            return list;
        }

        public NhanVienDto? GetById(int maNV)
        {
            const string query = @"
                SELECT MaNV, HoLot, Ten, GioiTinh, SoDienThoai, DiaChi, TenDangNhap, VaiTro, TrangThai, NgayTao, NgayCapNhat
                FROM NhanVien
                WHERE MaNV = @MaNV";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            using var r = cmd.ExecuteReader();
            return r.Read() ? MapRow(r) : null;
        }

        public (NhanVienDto? NhanVien, string? MatKhauHash) GetAuthInfoByTenDangNhap(string tenDangNhap)
        {
            const string query = @"
                SELECT MaNV, HoLot, Ten, GioiTinh, SoDienThoai, DiaChi, TenDangNhap, VaiTro, TrangThai, NgayTao, NgayCapNhat, MatKhauHash
                FROM NhanVien
                WHERE TenDangNhap = @TenDangNhap";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return (null, null);

            var nv = MapRow(r);
            string? hash = r.IsDBNull(11) ? null : r.GetString(11);
            return (nv, hash);
        }

        public int Insert(NhanVienDto nv, string matKhauHash)
        {
            const string query = @"
                INSERT INTO NhanVien (HoLot, Ten, GioiTinh, SoDienThoai, DiaChi, TenDangNhap, MatKhauHash, VaiTro, TrangThai)
                VALUES (@HoLot, @Ten, @GioiTinh, @SDT, @DiaChi, @TenDN, @Hash, @VaiTro, 'HOAT_DONG');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@HoLot", nv.HoLot);
            cmd.Parameters.AddWithValue("@Ten", nv.Ten);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
            cmd.Parameters.AddWithValue("@SDT", (object?)nv.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)nv.DiaChi ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TenDN", nv.TenDangNhap);
            cmd.Parameters.AddWithValue("@Hash", matKhauHash);
            cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(NhanVienDto nv, string? newMatKhauHash)
        {
            string query = newMatKhauHash == null
                ? @"UPDATE NhanVien
                    SET HoLot = @HoLot, Ten = @Ten, GioiTinh = @GioiTinh, SoDienThoai = @SDT,
                        DiaChi = @DiaChi, TenDangNhap = @TenDN, VaiTro = @VaiTro, NgayCapNhat = GETDATE()
                    WHERE MaNV = @Ma"
                : @"UPDATE NhanVien
                    SET HoLot = @HoLot, Ten = @Ten, GioiTinh = @GioiTinh, SoDienThoai = @SDT,
                        DiaChi = @DiaChi, TenDangNhap = @TenDN, VaiTro = @VaiTro, MatKhauHash = @Hash, NgayCapNhat = GETDATE()
                    WHERE MaNV = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", nv.MaNV);
            cmd.Parameters.AddWithValue("@HoLot", nv.HoLot);
            cmd.Parameters.AddWithValue("@Ten", nv.Ten);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
            cmd.Parameters.AddWithValue("@SDT", (object?)nv.SoDienThoai ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiaChi", (object?)nv.DiaChi ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TenDN", nv.TenDangNhap);
            cmd.Parameters.AddWithValue("@VaiTro", nv.VaiTro);
            if (newMatKhauHash != null) cmd.Parameters.AddWithValue("@Hash", newMatKhauHash);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE NhanVien SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaNV = @Id AND TrangThai = @Current";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maNV)
        {
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM DatPhong WHERE MaNV = @Id)
                      OR EXISTS (SELECT 1 FROM HoaDon WHERE MaNV = @Id)
                      OR EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNV = @Id OR MaNVXacNhan = @Id)
                      OR EXISTS (SELECT 1 FROM GiaoDichDiem WHERE MaNV = @Id)
                    THEN 1 ELSE 0 END";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maNV);
            return (int)cmd.ExecuteScalar()! == 1;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM NhanVien WHERE MaNV = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
