using System;

namespace HotelManagement.Dtos
{
    public class CTKhuyenMaiDto
    {
        public int MaCTKM { get; set; }
        public string TenCTKM { get; set; } = string.Empty;
        public string LoaiKhuyenMai { get; set; } = "LOAI_PHONG";
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = "DANG_HIEU_LUC";
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public string TrangThaiHienThi => TrangThai == "DA_HUY" ? "DA_HUY"
            : DateTime.Now < NgayBatDau ? "CHUA_BAT_DAU"
            : DateTime.Now > NgayKetThuc ? "DA_KET_THUC"
            : "DANG_HIEU_LUC";
    }

    public class KMTheoLoaiPhongDto
    {
        public int MaCTKM { get; set; }
        public int MaLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; } = string.Empty;
        public decimal GiaTheoDem { get; set; }
        public decimal PhanTramGiamGia { get; set; }

        public decimal GiaSauGiam => Math.Round(GiaTheoDem * (1 - PhanTramGiamGia / 100m), 0);
    }

    public class KMTheoHoaDonDto
    {
        public int MaCTKM { get; set; }
        public decimal MucHoaDonToiThieu { get; set; }
        public decimal SoTienGiam { get; set; }
    }
}
