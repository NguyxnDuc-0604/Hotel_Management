using System;

namespace HotelManagement.Dtos
{
    public static class VaiTroConstants
    {
        public const string ADMIN = "ADMIN";
        public const string QUAN_LY = "QUAN_LY";
        public const string LE_TAN = "LE_TAN";
        public const string NHAN_VIEN_KHO = "NHAN_VIEN_KHO";

        public static string GetTenHienThi(string vaiTro) => vaiTro switch
        {
            ADMIN => "Admin",
            QUAN_LY => "Quản lý khách sạn",
            LE_TAN => "Lễ tân",
            NHAN_VIEN_KHO => "Nhân viên kho",
            _ => vaiTro
        };
    }

    public class NhanVienDto
    {
        public int MaNV { get; set; }
        public string HoLot { get; set; } = string.Empty;
        public string Ten { get; set; } = string.Empty;
        public string GioiTinh { get; set; } = "KHONG_CONG_BO";
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string? MatKhauHash { get; set; }
        public string VaiTro { get; set; } = VaiTroConstants.LE_TAN;
        public string TrangThai { get; set; } = "HOAT_DONG";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public string HoTen => $"{HoLot} {Ten}".Trim();
        public string TenVaiTroHienThi => VaiTroConstants.GetTenHienThi(VaiTro);
    }
}
