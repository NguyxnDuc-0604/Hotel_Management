using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class TraCuuPhongBUS
    {
        private readonly PhongBUS _phong = new();
        private readonly CTKhuyenMaiBUS _km = new();

        public void LoadData()
        {
            _phong.LoadData();
            _km.LoadData();
        }

        public List<PhongTraCuuDto> Search(string keyword, string? trangThaiFilter = null)
        {
            var kmDangChay = _km.GetAll()
                .Where(k => k.LoaiKhuyenMai == "LOAI_PHONG" && k.TrangThaiHienThi == "DANG_HIEU_LUC")
                .ToList();

            var list = _phong.GetAll().Select(p =>
            {
                decimal maxPct = 0;
                string? tenKM = null;
                foreach (var km in kmDangChay)
                {
                    foreach (var ct in _km.GetChiTietLoaiPhong(km.MaCTKM))
                    {
                        if (ct.MaLoaiPhong == p.MaLoaiPhong && ct.PhanTramGiamGia > maxPct)
                        {
                            maxPct = ct.PhanTramGiamGia;
                            tenKM = km.TenCTKM;
                        }
                    }
                }

                return new PhongTraCuuDto
                {
                    MaPhong = p.MaPhong,
                    SoPhong = p.SoPhong,
                    Tang = p.Tang,
                    MaLoaiPhong = p.MaLoaiPhong,
                    TenLoaiPhong = p.TenLoaiPhong,
                    SoNguoiToiDa = p.SoNguoiToiDa,
                    GiaTheoDem = p.GiaTheoDem,
                    GiaTheoGio = p.GiaTheoGio,
                    PhanTramGiam = maxPct,
                    TenCTKM = tenKM,
                    TrangThai = p.TrangThai,
                    GhiChu = p.GhiChu
                };
            }).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(trangThaiFilter) && trangThaiFilter != "TAT_CA")
                list = list.Where(x => x.TrangThai == trangThaiFilter);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string k = keyword.Trim().ToLower();
                list = list.Where(x =>
                    x.SoPhong.ToLower().Contains(k) ||
                    x.TenLoaiPhong.ToLower().Contains(k) ||
                    ($"tầng {x.Tang}").Contains(k) ||
                    (x.GhiChu ?? "").ToLower().Contains(k));
            }

            return list.ToList();
        }
    }
}
