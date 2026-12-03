using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class VatTuDAO
    {
        public List<VatTuDto> GetAll()
        {
            var list = new List<VatTuDto>();
            const string query = @"
                SELECT vt.MaVT, vt.MaNCC, ncc.TenNCC, vt.TenVT, vt.DonViTinh,
                       vt.DonGiaNhapThoaThuan, vt.GiaNhap, vt.SoLuongTon,
                       vt.TrangThai, vt.NgayTao, vt.NgayCapNhat
                FROM VatTu vt
                INNER JOIN NhaCungCap ncc ON vt.MaNCC = ncc.MaNCC
                ORDER BY vt.MaVT";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new VatTuDto
                {
                    MaVT = r.GetInt32(0),
                    MaNCC = r.GetInt32(1),
                    TenNCC = r.GetString(2),
                    TenVT = r.GetString(3),
                    DonViTinh = r.GetString(4),
                    DonGiaNhapThoaThuan = r.GetDecimal(5),
                    GiaNhap = r.GetDecimal(6),
                    SoLuongTon = r.GetInt32(7),
                    TrangThai = r.GetString(8),
                    NgayTao = r.GetDateTime(9),
                    NgayCapNhat = r.IsDBNull(10) ? null : r.GetDateTime(10)
                });
            }
            return list;
        }

        public int Insert(VatTuDto vt)
        {
            const string query = @"
                INSERT INTO VatTu (MaNCC, TenVT, DonViTinh, DonGiaNhapThoaThuan, GiaNhap, SoLuongTon, TrangThai)
                VALUES (@MaNCC, @Ten, @DVT, @GiaThoaThuan, @GiaThoaThuan, 0, 'DANG_SU_DUNG');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaNCC", vt.MaNCC);
            cmd.Parameters.AddWithValue("@Ten", vt.TenVT);
            cmd.Parameters.AddWithValue("@DVT", vt.DonViTinh);
            cmd.Parameters.AddWithValue("@GiaThoaThuan", vt.DonGiaNhapThoaThuan);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(VatTuDto vt)
        {
            const string query = @"
                UPDATE VatTu
                SET MaNCC = @MaNCC, TenVT = @Ten, DonViTinh = @DVT,
                    DonGiaNhapThoaThuan = @GiaThoaThuan, NgayCapNhat = GETDATE()
                WHERE MaVT = @Ma";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Ma", vt.MaVT);
            cmd.Parameters.AddWithValue("@MaNCC", vt.MaNCC);
            cmd.Parameters.AddWithValue("@Ten", vt.TenVT);
            cmd.Parameters.AddWithValue("@DVT", vt.DonViTinh);
            cmd.Parameters.AddWithValue("@GiaThoaThuan", vt.DonGiaNhapThoaThuan);
            cmd.ExecuteNonQuery();
        }

        public bool ChangeStatus(int id, string current, string next)
        {
            const string query = @"
                UPDATE VatTu SET TrangThai = @Next, NgayCapNhat = GETDATE()
                WHERE MaVT = @Id AND TrangThai = @Current";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Current", current);
            cmd.Parameters.AddWithValue("@Next", next);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasReferences(int maVT)
        {
            const string query = "SELECT COUNT(1) FROM ChiTietPhieuNhap WHERE MaVT = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", maVT);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        public void Delete(int id)
        {
            const string query = "DELETE FROM VatTu WHERE MaVT = @Id";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
