using System;

namespace HotelManagement.Dtos
{
    public class DatPhongDto
    {
        public int MaDP { get; set; }
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public int MaKH { get; set; }
        public string TenKH { get; set; } = string.Empty;
        public string? SoDienThoaiKH { get; set; }
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = string.Empty;
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
        public decimal GiaTheoDem { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime NgayNhanPhongDuKien { get; set; }
        public DateTime NgayTraPhongDuKien { get; set; }
        public DateTime? NgayNhanPhongThucTe { get; set; }
        public DateTime? NgayTraPhongThucTe { get; set; }
        public int SoNguoi { get; set; } = 1;
        public decimal TienCoc { get; set; }
        public string TrangThai { get; set; } = "DA_DAT";
        public string? GhiChu { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public int SoDemDuKien => Math.Max(1, (int)Math.Ceiling((NgayTraPhongDuKien.Date - NgayNhanPhongDuKien.Date).TotalDays));
    }
}
