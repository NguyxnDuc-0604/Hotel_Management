using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class PhieuNhapBUS
    {
        private readonly PhieuNhapDAO _dao = new();
        private readonly NhaCungCapBUS _ncc = new();
        private readonly VatTuBUS _vt = new();
        private readonly NhanVienBUS _nv = new();

        private List<PhieuNhapDto> _dsPN = new();
        private List<ChiTietPhieuNhapDto> _dsCT = new();

        public void LoadData()
        {
            _dsPN = _dao.GetAll();
            _dsCT = _dao.GetAllChiTiet();
            _ncc.LoadData();
            _vt.LoadData();
            _nv.LoadData();
        }

        public List<PhieuNhapDto> GetAllPhieu() => _dsPN.ToList();
        public List<ChiTietPhieuNhapDto> GetChiTiet(int maPN) => _dsCT.Where(x => x.MaPN == maPN).ToList();

        public List<NhaCungCapDto> SearchNhaCungCap(string kw) =>
            _ncc.Search(kw).Where(x => x.TrangThai == "DANG_HOP_TAC").ToList();
        public NhaCungCapDto? TimNhaCungCap(int maNCC) =>
            _ncc.GetAll().FirstOrDefault(x => x.MaNCC == maNCC && x.TrangThai == "DANG_HOP_TAC");

        public List<VatTuDto> SearchVatTuByNCC(int maNCC, string kw) =>
            _vt.Search(kw).Where(x => x.MaNCC == maNCC && x.TrangThai == "DANG_SU_DUNG").ToList();
        public VatTuDto? TimVatTu(int maVT) =>
            _vt.GetAll().FirstOrDefault(x => x.MaVT == maVT && x.TrangThai == "DANG_SU_DUNG");

        public List<NhanVienDto> GetEmployeesForMonitoring() =>
            _nv.GetAll().Where(x => x.VaiTro == VaiTroConstants.NHAN_VIEN_KHO || x.VaiTro == VaiTroConstants.QUAN_LY)
               .OrderBy(x => x.HoTen).ToList();

        public string ThemVaoGio(List<ChiTietPhieuNhapDto> gio, VatTuDto? vt, int soLuong)
        {
            if (vt == null) return "Hãy chọn vật tư.";
            if (vt.TrangThai != "DANG_SU_DUNG") return $"Vật tư \"{vt.TenVT}\" đã ngừng sử dụng.";
            if (soLuong <= 0) return "Số lượng nhập phải lớn hơn 0.";

            var dong = gio.FirstOrDefault(x => x.MaVT == vt.MaVT);
            if (dong != null)
            {
                dong.SoLuong += soLuong;
                dong.ThanhTien = dong.SoLuong * dong.DonGiaNhap;
            }
            else
            {
                gio.Add(new ChiTietPhieuNhapDto
                {
                    MaVT = vt.MaVT,
                    TenVT = vt.TenVT,
                    DonViTinh = vt.DonViTinh,
                    SoLuong = soLuong,
                    DonGiaNhap = vt.DonGiaNhapThoaThuan,
                    ThanhTien = soLuong * vt.DonGiaNhapThoaThuan
                });
            }
            return "";
        }

        public string LapPhieuNhap(PhieuNhapDto pn, List<ChiTietPhieuNhapDto> gio)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.NHAN_VIEN_KHO, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (pn.MaNCC <= 0) return "Hãy chọn nhà cung cấp.";
            if (gio.Count == 0) return "Phiếu nhập chưa có vật tư nào.";

            pn.MaNV = AuthSession.CurrentUser!.MaNV;
            pn.TongTien = gio.Sum(x => x.ThanhTien);
            pn.MaPN = _dao.InsertFull(pn, gio);
            LoadData();
            return "";
        }

        public string DuyetPhieu(int maPN)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            try
            {
                _dao.Confirm(maPN, AuthSession.CurrentUser!.MaNV);
                LoadData();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string HuyPhieu(int maPN)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.NHAN_VIEN_KHO, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.Cancel(maPN))
                return "Chỉ có thể hủy phiếu nhập đang ở trạng thái CHỜ XÁC NHẬN.";

            LoadData();
            return "";
        }
    }
}
