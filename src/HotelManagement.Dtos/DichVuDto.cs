using System;

namespace HotelManagement.Dtos
{
    public class DichVuDto
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = "DICH_VU";
        public string DonViTinh { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public string TrangThai { get; set; } = "DANG_KINH_DOANH";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
