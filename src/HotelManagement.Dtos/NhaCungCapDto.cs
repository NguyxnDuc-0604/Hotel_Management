using System;

namespace HotelManagement.Dtos
{
    public class NhaCungCapDto
    {
        public int MaNCC { get; set; }
        public string TenNCC { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public string TrangThai { get; set; } = "DANG_HOP_TAC";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
