using System;

namespace HotelManagement.Dtos
{
    public class HoaDonDto
    {
        public int MaHD { get; set; }
        public int? MaDP { get; set; }
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public int? MaKH { get; set; }
        public string? TenKH { get; set; }
        public string? SoDienThoaiKH { get; set; }
        public int? MaCTKMDonHang { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public decimal TamTinh { get; set; }
        public decimal TienGiamDonHang { get; set; }
        public int DiemSuDung { get; set; }
        public decimal TienGiamDiem { get; set; }
        public int DiemDuocCong { get; set; }
        public decimal TyLeVAT { get; set; }
        public decimal TienVAT { get; set; }
        public decimal TienCocDaTru { get; set; }
        public decimal TongThanhToan { get; set; }
        public string? PhuongThucThanhToan { get; set; }
        public string TrangThai { get; set; } = "HOAN_TAT";

        public string TenKhachHienThi => string.IsNullOrWhiteSpace(TenKH) ? "Khách lẻ" : TenKH;
    }

    public class ChiTietHoaDonDto
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public string LoaiMuc { get; set; } = "TIEN_PHONG"; // TIEN_PHONG | DICH_VU
        public int? MaPhong { get; set; }
        public int? MaDV { get; set; }
        public int? MaCTKM { get; set; }
        public string TenMuc { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get; set; }

        public decimal PhanTramGiamGia =>
            SoLuong > 0 && DonGia > 0 ? Math.Round(GiamGia * 100m / (SoLuong * DonGia), 2) : 0m;
    }
}
