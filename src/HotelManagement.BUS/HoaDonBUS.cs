using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAO _dao = new();
        private readonly PhongBUS _phong = new();
        private readonly DichVuBUS _dv = new();
        private readonly KhachHangBUS _kh = new();
        private readonly NhanVienBUS _nv = new();
        private readonly CTKhuyenMaiBUS _km = new();
        private readonly DatPhongBUS _dp = new();

        private List<HoaDonDto> _dsHD = new();
        private List<ChiTietHoaDonDto> _dsCT = new();

        public void LoadData()
        {
            _dsHD = _dao.GetAll();
            _dsCT = _dao.GetAllChiTiet();
            _phong.LoadData();
            _dv.LoadData();
            _kh.LoadData();
            _nv.LoadData();
            _km.LoadData();
            _dp.LoadData();
            new ThamSoBUS().LoadData();
        }

        public decimal TyLeVAT => ThamSoBUS.GetValue("TY_LE_VAT", 10);
        public decimal GiaTriMotDiem => ThamSoBUS.GetValue("GIA_TRI_DIEM", 1000);
        public decimal TienMoiDiemCong => ThamSoBUS.GetValue("TIEN_MOI_DIEM", 50000);

        public List<HoaDonDto> GetAllHoaDon() => _dsHD.ToList();
        public List<ChiTietHoaDonDto> GetChiTiet(int maHD) => _dsCT.Where(x => x.MaHD == maHD).ToList();

        public List<NhanVienDto> GetEmployeesForMonitoring() =>
            _nv.GetAll().Where(x => x.VaiTro == VaiTroConstants.LE_TAN || x.VaiTro == VaiTroConstants.QUAN_LY)
               .OrderBy(x => x.HoTen).ToList();

        public List<PhongDto> SearchPhongChoThanhToan(string kw) =>
            _phong.Search(kw).Where(x => x.TrangThai != "BAO_TRI" && x.TrangThai != "NGUNG_HOAT_DONG").ToList();

        public PhongDto? TimPhong(int maPhong) =>
            _phong.GetAll().FirstOrDefault(x => x.MaPhong == maPhong && x.TrangThai != "BAO_TRI" && x.TrangThai != "NGUNG_HOAT_DONG");

        public List<DichVuDto> SearchDichVu(string kw) =>
            _dv.Search(kw).Where(x => x.TrangThai == "DANG_KINH_DOANH").ToList();

        public DichVuDto? TimDichVu(int maDV) =>
            _dv.GetAll().FirstOrDefault(x => x.MaDV == maDV && x.TrangThai == "DANG_KINH_DOANH");

        public List<KhachHangDto> SearchKhachHang(string kw) =>
            _kh.Search(kw).Where(x => x.TrangThai == "HOAT_DONG").ToList();

        public KhachHangDto? TimKhachHang(int maKH) =>
            _kh.GetAll().FirstOrDefault(x => x.MaKH == maKH && x.TrangThai == "HOAT_DONG");

        public NhanVienDto? TimNhanVien(int maNV) =>
            _nv.GetAll().FirstOrDefault(x => x.MaNV == maNV && x.TrangThai == "HOAT_DONG"
                                             && (x.VaiTro == VaiTroConstants.LE_TAN || x.VaiTro == VaiTroConstants.QUAN_LY));

        public List<DatPhongDto> SearchDatPhongDangO(string kw)
        {
            var q = _dp.GetAll().Where(x => x.TrangThai == "DANG_O" || x.TrangThai == "DA_DAT");
            if (string.IsNullOrWhiteSpace(kw)) return q.ToList();
            string k = kw.Trim().ToLower();
            return q.Where(x =>
                x.MaDP.ToString().Contains(k) ||
                x.SoPhong.ToLower().Contains(k) ||
                x.TenKH.ToLower().Contains(k) ||
                (x.SoDienThoaiKH ?? "").Contains(k)).ToList();
        }

        public DatPhongDto? TimDatPhong(int maDP) => _dp.GetAll().FirstOrDefault(x => x.MaDP == maDP);

        private IEnumerable<CTKhuyenMaiDto> UuDaiHieuLuc(string loai) =>
            _km.GetAll().Where(x => x.LoaiKhuyenMai == loai && x.TrangThaiHienThi == "DANG_HIEU_LUC");

        public (int? MaCTKM, decimal PhanTram) UuDaiLoaiPhong(int maLoaiPhong)
        {
            int? maCTKM = null;
            decimal phanTramCaoNhat = 0;

            foreach (var km in UuDaiHieuLuc("LOAI_PHONG"))
            {
                foreach (var ct in _km.GetChiTietLoaiPhong(km.MaCTKM))
                {
                    if (ct.MaLoaiPhong == maLoaiPhong && ct.PhanTramGiamGia > phanTramCaoNhat)
                    {
                        maCTKM = km.MaCTKM;
                        phanTramCaoNhat = ct.PhanTramGiamGia;
                    }
                }
            }
            return (maCTKM, phanTramCaoNhat);
        }

        public (int? MaCTKM, decimal TienGiam) UuDaiHoaDon(decimal tamTinh)
        {
            int? maCTKM = null;
            decimal giamCaoNhat = 0;
            decimal mucCaoNhat = 0;

            foreach (var km in UuDaiHieuLuc("HOA_DON"))
            {
                foreach (var muc in _km.GetChiTietHoaDon(km.MaCTKM))
                {
                    if (tamTinh < muc.MucHoaDonToiThieu) continue;
                    bool totHon = muc.SoTienGiam > giamCaoNhat ||
                                  (muc.SoTienGiam == giamCaoNhat && muc.MucHoaDonToiThieu > mucCaoNhat);
                    if (totHon)
                    {
                        maCTKM = km.MaCTKM;
                        giamCaoNhat = muc.SoTienGiam;
                        mucCaoNhat = muc.MucHoaDonToiThieu;
                    }
                }
            }
            return (maCTKM, giamCaoNhat);
        }

        public string ThemPhongVaoGio(List<ChiTietHoaDonDto> gio, PhongDto? p, int soDem, bool tinhTheoGio = false)
        {
            if (p == null) return "Hãy chọn phòng.";
            if (p.TrangThai is "BAO_TRI" or "NGUNG_HOAT_DONG")
                return $"Phòng {p.SoPhong} đang bảo trì hoặc ngừng hoạt động.";
            if (soDem <= 0) return tinhTheoGio ? "Số giờ phải lớn hơn 0." : "Số đêm lưu trú phải lớn hơn 0.";

            decimal donGia = tinhTheoGio ? p.GiaTheoGio : p.GiaTheoDem;
            var uuDai = tinhTheoGio ? (MaCTKM: (int?)null, PhanTram: 0m) : UuDaiLoaiPhong(p.MaLoaiPhong);
            string labelDonVi = tinhTheoGio ? "giờ" : "đêm";
            string tenMuc = $"Phòng {p.SoPhong} - {p.TenLoaiPhong} ({labelDonVi})";

            var dong = gio.FirstOrDefault(x => x.LoaiMuc == "TIEN_PHONG" && x.MaPhong == p.MaPhong && x.DonGia == donGia);
            if (dong != null)
            {
                dong.SoLuong += soDem;
                dong.MaCTKM = uuDai.MaCTKM;
                dong.GiamGia = Math.Round(dong.SoLuong * dong.DonGia * uuDai.PhanTram / 100m, 0);
                dong.ThanhTien = dong.SoLuong * dong.DonGia - dong.GiamGia;
            }
            else
            {
                decimal giam = Math.Round(soDem * donGia * uuDai.PhanTram / 100m, 0);
                gio.Add(new ChiTietHoaDonDto
                {
                    LoaiMuc = "TIEN_PHONG",
                    MaPhong = p.MaPhong,
                    MaCTKM = uuDai.MaCTKM,
                    TenMuc = tenMuc,
                    SoLuong = soDem,
                    DonGia = donGia,
                    GiamGia = giam,
                    ThanhTien = soDem * donGia - giam
                });
            }
            return "";
        }

        public string ThemDichVuVaoGio(List<ChiTietHoaDonDto> gio, DichVuDto? dv, int soLuong)
        {
            if (dv == null) return "Hãy chọn dịch vụ.";
            if (dv.TrangThai != "DANG_KINH_DOANH") return $"Dịch vụ \"{dv.TenDV}\" đã ngừng kinh doanh.";
            if (soLuong <= 0) return "Số lượng phải lớn hơn 0.";

            var dong = gio.FirstOrDefault(x => x.LoaiMuc == "DICH_VU" && x.MaDV == dv.MaDV);
            if (dong != null)
            {
                dong.SoLuong += soLuong;
                dong.ThanhTien = dong.SoLuong * dong.DonGia - dong.GiamGia;
            }
            else
            {
                gio.Add(new ChiTietHoaDonDto
                {
                    LoaiMuc = "DICH_VU",
                    MaDV = dv.MaDV,
                    TenMuc = dv.TenDV,
                    SoLuong = soLuong,
                    DonGia = dv.DonGia,
                    GiamGia = 0m,
                    ThanhTien = soLuong * dv.DonGia
                });
            }
            return "";
        }

        public void XoaKhoiGio(List<ChiTietHoaDonDto> gio, int index)
        {
            if (index >= 0 && index < gio.Count) gio.RemoveAt(index);
        }

        public (decimal TamTinh, decimal TienGiamHD, decimal TienGiamDiem, decimal VAT, decimal CocDaTru, decimal Tong)
            XemTruoc(List<ChiTietHoaDonDto> gio, int diem, decimal tienCoc = 0)
        {
            decimal tam = gio.Sum(x => x.ThanhTien);
            decimal giamHD = Math.Min(tam, UuDaiHoaDon(tam).TienGiam);
            decimal giamDiem = diem * GiaTriMotDiem;
            decimal sauGiam = Math.Max(0, tam - giamHD - giamDiem);
            decimal vat = Math.Round(sauGiam * TyLeVAT / 100m, 0);
            decimal tongTruocCoc = sauGiam + vat;
            decimal coc = Math.Min(tongTruocCoc, Math.Max(0, tienCoc));
            decimal tong = Math.Max(0, tongTruocCoc - coc);
            return (tam, giamHD, giamDiem, vat, coc, tong);
        }

        public string LapHoaDon(HoaDonDto hd, List<ChiTietHoaDonDto> gio)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.LE_TAN, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            LoadData();

            var nv = TimNhanVien(hd.MaNV);
            if (nv == null || nv.MaNV != AuthSession.CurrentUser!.MaNV)
                return "Nhân viên lập hóa đơn không hợp lệ hoặc tài khoản đã bị khóa.";

            KhachHangDto? kh = null;
            if (hd.MaKH.HasValue)
            {
                kh = TimKhachHang(hd.MaKH.Value);
                if (kh == null) return "Khách hàng không tồn tại hoặc đã bị khóa.";
            }

            if (gio.Count == 0) return "Hóa đơn chưa có tiền phòng hoặc dịch vụ nào.";
            if (string.IsNullOrEmpty(hd.PhuongThucThanhToan)) return "Hãy chọn phương thức thanh toán.";

            decimal tamTinh = gio.Sum(x => x.ThanhTien);
            var kmHD = UuDaiHoaDon(tamTinh);
            decimal giamHD = Math.Min(tamTinh, kmHD.TienGiam);

            if (hd.DiemSuDung < 0) return "Số điểm sử dụng không hợp lệ.";
            if (hd.DiemSuDung > 0)
            {
                if (kh == null) return "Khách vãng lai không thể sử dụng điểm tích lũy.";
                if (hd.DiemSuDung < 100) return "Cần tối thiểu 100 điểm để quy đổi giảm giá.";
                if (hd.DiemSuDung > kh.DiemTichLuy) return $"Khách hàng chỉ có {kh.DiemTichLuy:N0} điểm.";
                if (hd.DiemSuDung * GiaTriMotDiem > tamTinh - giamHD)
                    return "Tiền quy đổi điểm vượt quá giá trị hóa đơn sau khuyến mãi.";
            }

            var tien = XemTruoc(gio, hd.DiemSuDung, hd.TienCocDaTru);
            hd.MaCTKMDonHang = kmHD.MaCTKM;
            hd.TamTinh = tien.TamTinh;
            hd.TienGiamDonHang = tien.TienGiamHD;
            hd.TienGiamDiem = tien.TienGiamDiem;
            hd.TyLeVAT = TyLeVAT;
            hd.TienVAT = tien.VAT;
            hd.TienCocDaTru = tien.CocDaTru;
            hd.TongThanhToan = tien.Tong;
            hd.DiemDuocCong = kh != null && TienMoiDiemCong > 0
                ? (int)Math.Floor((tien.TamTinh - tien.TienGiamHD - tien.TienGiamDiem + tien.VAT) / TienMoiDiemCong)
                : 0;
            hd.TrangThai = "HOAN_TAT";

            try
            {
                hd.MaHD = _dao.InsertFull(hd, gio);
                hd.NgayLap = DateTime.Now;
                hd.TenNV = nv.HoTen;
                hd.TenKH = kh?.HoTen;
                hd.SoDienThoaiKH = kh?.SoDienThoai;
                LoadData();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string HuyHoaDon(int maHD)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.LE_TAN, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            try
            {
                _dao.Cancel(maHD, AuthSession.CurrentUser!.MaNV);
                LoadData();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
