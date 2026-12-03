using System;

namespace HotelManagement.Dtos
{
    public class LoaiPhongDto
    {
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
        public decimal GiaTheoDem { get; set; }
        public decimal GiaTheoGio { get; set; }
        public int SoNguoiToiDa { get; set; } = 2;
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = "HOAT_DONG";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
