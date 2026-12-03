using System;

namespace HotelManagement.Dtos
{
    public class PhieuNhapDto
    {
        public int MaPN { get; set; }
        public int MaNCC { get; set; }
        public string TenNCC { get; set; } = string.Empty;
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public int? MaNVXacNhan { get; set; }
        public string? TenNVXacNhan { get; set; }
        public DateTime NgayNhap { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public DateTime? NgayXacNhan { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "CHO_XAC_NHAN";
        public string? GhiChu { get; set; }
    }

    public class ChiTietPhieuNhapDto
    {
        public int MaPN { get; set; }
        public int MaVT { get; set; }
        public string TenVT { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
