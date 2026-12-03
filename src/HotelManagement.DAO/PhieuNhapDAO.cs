using Microsoft.Data.SqlClient;
using HotelManagement.Dtos;

namespace HotelManagement.DAO
{
    public class PhieuNhapDAO
    {
        public List<PhieuNhapDto> GetAll()
        {
            var list = new List<PhieuNhapDto>();
            const string query = @"
                SELECT pn.MaPN, pn.MaNCC, ncc.TenNCC, pn.MaNV, nv.HoLot + N' ' + nv.Ten AS TenNV,
                       pn.MaNVXacNhan, nvxn.HoLot + N' ' + nvxn.Ten AS TenNVXacNhan,
                       pn.NgayNhap, pn.NgayCapNhat, pn.NgayXacNhan, pn.TongTien, pn.TrangThai, pn.GhiChu
                FROM PhieuNhap pn
                INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                INNER JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                LEFT JOIN NhanVien nvxn ON pn.MaNVXacNhan = nvxn.MaNV
                ORDER BY pn.MaPN DESC";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new PhieuNhapDto
                {
                    MaPN = r.GetInt32(0),
                    MaNCC = r.GetInt32(1),
                    TenNCC = r.GetString(2),
                    MaNV = r.GetInt32(3),
                    TenNV = r.GetString(4),
                    MaNVXacNhan = r.IsDBNull(5) ? null : r.GetInt32(5),
                    TenNVXacNhan = r.IsDBNull(6) ? null : r.GetString(6),
                    NgayNhap = r.GetDateTime(7),
                    NgayCapNhat = r.IsDBNull(8) ? null : r.GetDateTime(8),
                    NgayXacNhan = r.IsDBNull(9) ? null : r.GetDateTime(9),
                    TongTien = r.GetDecimal(10),
                    TrangThai = r.GetString(11),
                    GhiChu = r.IsDBNull(12) ? null : r.GetString(12)
                });
            }
            return list;
        }

        public List<ChiTietPhieuNhapDto> GetAllChiTiet()
        {
            var list = new List<ChiTietPhieuNhapDto>();
            const string query = @"
                SELECT ct.MaPN, ct.MaVT, vt.TenVT, vt.DonViTinh, ct.SoLuong, ct.DonGiaNhap, ct.ThanhTien
                FROM ChiTietPhieuNhap ct
                INNER JOIN VatTu vt ON ct.MaVT = vt.MaVT
                ORDER BY ct.MaPN, ct.MaVT";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ChiTietPhieuNhapDto
                {
                    MaPN = r.GetInt32(0),
                    MaVT = r.GetInt32(1),
                    TenVT = r.GetString(2),
                    DonViTinh = r.GetString(3),
                    SoLuong = r.GetInt32(4),
                    DonGiaNhap = r.GetDecimal(5),
                    ThanhTien = r.GetDecimal(6)
                });
            }
            return list;
        }

        public int InsertFull(PhieuNhapDto pn, List<ChiTietPhieuNhapDto> cts)
        {
            const string qPN = @"
                INSERT INTO PhieuNhap (MaNCC, MaNV, NgayNhap, TongTien, TrangThai, GhiChu)
                VALUES (@MaNCC, @MaNV, GETDATE(), @TongTien, 'CHO_XAC_NHAN', @GhiChu);
                SELECT CAST(SCOPE_IDENTITY() AS int);";
            const string qCT = @"
                INSERT INTO ChiTietPhieuNhap (MaPN, MaVT, SoLuong, DonGiaNhap, ThanhTien)
                VALUES (@MaPN, @MaVT, @SL, @Gia, @ThanhTien)";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                int maPN;
                using (var cmd = new SqlCommand(qPN, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
                    cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
                    cmd.Parameters.AddWithValue("@TongTien", pn.TongTien);
                    cmd.Parameters.AddWithValue("@GhiChu", (object?)pn.GhiChu ?? DBNull.Value);
                    maPN = (int)cmd.ExecuteScalar()!;
                }

                foreach (var ct in cts)
                {
                    using var cmd = new SqlCommand(qCT, conn, tran);
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    cmd.Parameters.AddWithValue("@MaVT", ct.MaVT);
                    cmd.Parameters.AddWithValue("@SL", ct.SoLuong);
                    cmd.Parameters.AddWithValue("@Gia", ct.DonGiaNhap);
                    cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
                return maPN;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void Confirm(int maPN, int maNVXacNhan)
        {
            const string qCheck = @"
                SELECT pn.TrangThai, ncc.TrangThai
                FROM PhieuNhap pn
                INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                WHERE pn.MaPN = @MaPN";
            const string qCT = @"
                SELECT ct.MaVT, ct.SoLuong, ct.DonGiaNhap, vt.TenVT, vt.TrangThai
                FROM ChiTietPhieuNhap ct
                INNER JOIN VatTu vt ON ct.MaVT = vt.MaVT
                WHERE ct.MaPN = @MaPN";
            const string qUpdPN = @"
                UPDATE PhieuNhap
                SET TrangThai = 'DA_XAC_NHAN', MaNVXacNhan = @MaNVXN, NgayXacNhan = GETDATE(), NgayCapNhat = GETDATE()
                WHERE MaPN = @MaPN AND TrangThai = 'CHO_XAC_NHAN'";
            const string qUpdVT = @"
                UPDATE VatTu
                SET SoLuongTon = SoLuongTon + @SL, GiaNhap = @Gia, NgayCapNhat = GETDATE()
                WHERE MaVT = @MaVT";

            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmd = new SqlCommand(qCheck, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    using var r = cmd.ExecuteReader();
                    if (!r.Read()) throw new InvalidOperationException("Không tìm thấy phiếu nhập.");
                    if (r.GetString(0) != "CHO_XAC_NHAN")
                        throw new InvalidOperationException("Chỉ có thể duyệt phiếu đang ở trạng thái CHỜ XÁC NHẬN.");
                    if (r.GetString(1) != "DANG_HOP_TAC")
                        throw new InvalidOperationException("Nhà cung cấp đã ngừng hợp tác, không thể duyệt phiếu nhập.");
                }

                var items = new List<(int MaVT, int SL, decimal Gia, string TenVT, string TT)>();
                using (var cmd = new SqlCommand(qCT, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    using var r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        items.Add((r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2), r.GetString(3), r.GetString(4)));
                    }
                }

                foreach (var it in items)
                {
                    if (it.TT != "DANG_SU_DUNG")
                        throw new InvalidOperationException($"Vật tư \"{it.TenVT}\" đã ngừng sử dụng, không thể duyệt.");
                }

                using (var cmd = new SqlCommand(qUpdPN, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    cmd.Parameters.AddWithValue("@MaNVXN", maNVXacNhan);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Trạng thái phiếu nhập đã thay đổi.");
                }

                foreach (var it in items)
                {
                    using var cmd = new SqlCommand(qUpdVT, conn, tran);
                    cmd.Parameters.AddWithValue("@SL", it.SL);
                    cmd.Parameters.AddWithValue("@Gia", it.Gia);
                    cmd.Parameters.AddWithValue("@MaVT", it.MaVT);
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

        public bool Cancel(int maPN)
        {
            const string query = @"
                UPDATE PhieuNhap SET TrangThai = 'DA_HUY', NgayCapNhat = GETDATE()
                WHERE MaPN = @MaPN AND TrangThai = 'CHO_XAC_NHAN'";
            using var conn = MyConnection.CreateConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaPN", maPN);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
