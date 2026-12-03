using System;

namespace HotelManagement.Dtos
{
    public class PhongDto
    {
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = string.Empty;
        public int Tang { get; set; } = 1;
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
        public decimal GiaTheoDem { get; set; }
        public decimal GiaTheoGio { get; set; }
        public int SoNguoiToiDa { get; set; }
        public decimal GiaSauGiam { get; set; }
        public string TrangThai { get; set; } = "TRONG";
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public string TenHienThi => $"Phòng {SoPhong} - {TenLoaiPhong}";
    }

    public class PhongTraCuuDto
    {
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = string.Empty;
        public int Tang { get; set; }
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
        public int SoNguoiToiDa { get; set; }
        public decimal GiaTheoDem { get; set; }
        public decimal GiaTheoGio { get; set; }
        public decimal PhanTramGiam { get; set; }
        public decimal GiaHienTai => Math.Round(GiaTheoDem * (1 - PhanTramGiam / 100m), 0);
        public string? TenCTKM { get; set; }
        public string TrangThai { get; set; } = "TRONG";
        public string? GhiChu { get; set; }
    }
}
