using System;

namespace HotelManagement.Dtos
{
    public class KhachHangDto
    {
        public int MaKH { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? CCCD { get; set; }
        public string? DiaChi { get; set; }
        public int DiemTichLuy { get; set; }
        public int SoHoaDon { get; set; }
        public string TrangThai { get; set; } = "HOAT_DONG";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
