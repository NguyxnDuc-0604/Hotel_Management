using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class ThongKeBUS
    {
        private readonly HoaDonDAO _hdDao = new();
        private readonly PhieuNhapDAO _pnDao = new();

        private List<HoaDonDto> _hd = new();
        private List<ChiTietHoaDonDto> _ct = new();
        private List<PhieuNhapDto> _pn = new();

        public void LoadData()
        {
            _hd = _hdDao.GetAll();
            _ct = _hdDao.GetAllChiTiet();
            _pn = _pnDao.GetAll();
        }

        private IEnumerable<HoaDonDto> HoaDonHoanTat => _hd.Where(h => h.TrangThai == "HOAN_TAT");
        private IEnumerable<PhieuNhapDto> PhieuDaXacNhan => _pn.Where(p => p.TrangThai == "DA_XAC_NHAN");

        private static DateTime NgayChi(PhieuNhapDto p) => p.NgayXacNhan ?? p.NgayNhap;
        private static int Quy(DateTime d) => (d.Month - 1) / 3 + 1;

        public List<int> GetNam()
        {
            return _hd.Select(h => h.NgayLap.Year)
                .Concat(_pn.Select(p => NgayChi(p).Year))
                .Append(DateTime.Now.Year)
                .Distinct()
                .OrderByDescending(x => x)
                .ToList();
        }

        public string KiemTraKhoang(DateTime tu, DateTime den) =>
            tu.Date > den.Date ? "Ngày bắt đầu không được lớn hơn ngày kết thúc." : "";

        private ThongKeThuChiDto TinhKy(string ky, Func<DateTime, bool> trongKy)
        {
            var hd = HoaDonHoanTat.Where(h => trongKy(h.NgayLap)).ToList();
            var pn = PhieuDaXacNhan.Where(p => trongKy(NgayChi(p))).ToList();
            var details = _ct.ToLookup(x => x.MaHD);

            decimal thuPhong = 0m;
            decimal thuDichVu = 0m;
            foreach (var h in hd)
            {
                var cts = details[h.MaHD].ToList();
                thuPhong += cts.Where(x => x.LoaiMuc == "TIEN_PHONG").Sum(x => x.ThanhTien);
                thuDichVu += cts.Where(x => x.LoaiMuc == "DICH_VU").Sum(x => x.ThanhTien);
            }

            return new ThongKeThuChiDto
            {
                Ky = ky,
                SoHoaDon = hd.Count,
                Thu = hd.Sum(h => h.TongThanhToan + h.TienCocDaTru),
                ThuTienPhong = thuPhong,
                ThuDichVu = thuDichVu,
                SoPhieuNhap = pn.Count,
                Chi = pn.Sum(p => p.TongTien)
            };
        }

        private static List<ThongKeThuChiDto> ThemTong(List<ThongKeThuChiDto> rows)
        {
            rows.Add(new ThongKeThuChiDto
            {
                Ky = "TỔNG CỘNG",
                SoHoaDon = rows.Sum(r => r.SoHoaDon),
                Thu = rows.Sum(r => r.Thu),
                ThuTienPhong = rows.Sum(r => r.ThuTienPhong),
                ThuDichVu = rows.Sum(r => r.ThuDichVu),
                SoPhieuNhap = rows.Sum(r => r.SoPhieuNhap),
                Chi = rows.Sum(r => r.Chi)
            });
            return rows;
        }

        public List<ThongKeThuChiDto> TheoKhoang(DateTime tu, DateTime den)
        {
            DateTime a = tu.Date;
            DateTime b = den.Date.AddDays(1);
            var dong = TinhKy($"{a:dd/MM/yyyy} - {den.Date:dd/MM/yyyy}", d => d >= a && d < b);
            return new List<ThongKeThuChiDto> { dong };
        }

        public List<ThongKeThuChiDto> TheoThang(int nam)
        {
            var rows = new List<ThongKeThuChiDto>();
            for (int m = 1; m <= 12; m++)
            {
                int thang = m;
                rows.Add(TinhKy($"Tháng {m}/{nam}", d => d.Year == nam && d.Month == thang));
            }
            return ThemTong(rows);
        }

        public List<ThongKeThuChiDto> TheoQuy(int nam)
        {
            var rows = new List<ThongKeThuChiDto>();
            for (int q = 1; q <= 4; q++)
            {
                int quy = q;
                rows.Add(TinhKy($"Quý {q}/{nam}", d => d.Year == nam && Quy(d) == quy));
            }
            return ThemTong(rows);
        }

        public List<ThongKeThuChiDto> TheoNam()
        {
            var rows = new List<ThongKeThuChiDto>();
            foreach (int nam in GetNam().OrderBy(x => x))
            {
                int n = nam;
                rows.Add(TinhKy($"Năm {n}", d => d.Year == n));
            }
            return ThemTong(rows);
        }

        private static List<ThongKeQuyDto> PivotQuy<T>(
            IEnumerable<T> nguon, Func<T, string> khoa, Func<T, DateTime> ngay,
            Func<T, decimal> tien, int nam)
        {
            var rows = nguon
                .Where(x => ngay(x).Year == nam)
                .GroupBy(khoa)
                .Select(g => new ThongKeQuyDto
                {
                    Ten = g.Key,
                    Q1 = g.Where(x => Quy(ngay(x)) == 1).Sum(tien),
                    Q2 = g.Where(x => Quy(ngay(x)) == 2).Sum(tien),
                    Q3 = g.Where(x => Quy(ngay(x)) == 3).Sum(tien),
                    Q4 = g.Where(x => Quy(ngay(x)) == 4).Sum(tien)
                })
                .OrderByDescending(r => r.TongCong)
                .ToList();

            rows.Add(new ThongKeQuyDto
            {
                Ten = "TỔNG CỘNG",
                Q1 = rows.Sum(r => r.Q1),
                Q2 = rows.Sum(r => r.Q2),
                Q3 = rows.Sum(r => r.Q3),
                Q4 = rows.Sum(r => r.Q4)
            });
            return rows;
        }

        public List<ThongKeQuyDto> TheoNhanVien(int nam) =>
            PivotQuy(HoaDonHoanTat, h => $"{h.MaNV} - {h.TenNV}",
                h => h.NgayLap, h => h.TongThanhToan + h.TienCocDaTru, nam);

        public List<ThongKeQuyDto> TheoKhachHang(int nam) =>
            PivotQuy(HoaDonHoanTat,
                h => h.MaKH.HasValue ? $"{h.MaKH} - {h.TenKH}" : "Khách lẻ",
                h => h.NgayLap, h => h.TongThanhToan + h.TienCocDaTru, nam);

        public List<ThongKeQuyDto> TheoPhongDichVu(int nam)
        {
            var dong = from ct in _ct
                       join h in HoaDonHoanTat on ct.MaHD equals h.MaHD
                       let doanhThuSauKM = h.TamTinh > 0
                           ? ct.ThanhTien * Math.Max(0m, h.TamTinh - h.TienGiamDonHang) / h.TamTinh
                           : 0m
                       select new
                       {
                           Ten = (ct.LoaiMuc == "TIEN_PHONG" ? "[Phòng] " : "[DV] ") + ct.TenMuc,
                           h.NgayLap,
                           DoanhThu = doanhThuSauKM
                       };

            return PivotQuy(dong, x => x.Ten, x => x.NgayLap, x => x.DoanhThu, nam);
        }
    }
}
