using System;

namespace HotelManagement.Dtos
{
    public class VatTuDto
    {
        public int MaVT { get; set; }
        public int MaNCC { get; set; }
        public string TenNCC { get; set; } = string.Empty;
        public string TenVT { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public decimal DonGiaNhapThoaThuan { get; set; }
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThai { get; set; } = "DANG_SU_DUNG";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
