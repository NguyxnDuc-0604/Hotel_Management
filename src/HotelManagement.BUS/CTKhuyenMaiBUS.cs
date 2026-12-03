using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class CTKhuyenMaiBUS
    {
        private readonly CTKhuyenMaiDAO _dao = new();
        private readonly LoaiPhongBUS _lp = new();
        private List<CTKhuyenMaiDto> _ds = new();
        private List<KMTheoLoaiPhongDto> _ctLP = new();
        private List<KMTheoHoaDonDto> _ctHD = new();

        public void LoadData()
        {
            _ds = _dao.GetAll();
            _ctLP = _dao.GetAllChiTietLoaiPhong();
            _ctHD = _dao.GetAllChiTietHoaDon();
            _lp.LoadData();
        }

        public List<CTKhuyenMaiDto> GetAll() => _ds.ToList();
        public List<KMTheoLoaiPhongDto> GetChiTietLoaiPhong(int maCTKM) =>
            _ctLP.Where(x => x.MaCTKM == maCTKM).ToList();
        public List<KMTheoHoaDonDto> GetChiTietHoaDon(int maCTKM) =>
            _ctHD.Where(x => x.MaCTKM == maCTKM).OrderBy(x => x.MucHoaDonToiThieu).ToList();
        public List<LoaiPhongDto> SearchLoaiPhong(string kw) =>
            _lp.Search(kw).Where(x => x.TrangThai == "HOAT_DONG").ToList();
        public LoaiPhongDto? TimLoaiPhong(int maLP) =>
            _lp.GetAll().FirstOrDefault(x => x.MaLoaiPhong == maLP);

        public List<CTKhuyenMaiDto> Search(string keyword, string? loaiFilter = null, string? trangThaiFilter = null)
        {
            IEnumerable<CTKhuyenMaiDto> q = _ds;
            if (!string.IsNullOrWhiteSpace(loaiFilter) && loaiFilter != "TAT_CA")
                q = q.Where(x => x.LoaiKhuyenMai == loaiFilter);
            if (!string.IsNullOrWhiteSpace(trangThaiFilter) && trangThaiFilter != "TAT_CA")
                q = q.Where(x => x.TrangThaiHienThi == trangThaiFilter);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string k = keyword.Trim().ToLower();
                q = q.Where(x => x.MaCTKM.ToString().Contains(k) || x.TenCTKM.ToLower().Contains(k));
            }
            return q.ToList();
        }

        private string Validate(CTKhuyenMaiDto km, List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            if (string.IsNullOrWhiteSpace(km.TenCTKM)) return "Tên chương trình khuyến mãi không được để trống.";
            if (km.NgayKetThuc <= km.NgayBatDau) return "Ngày kết thúc phải sau ngày bắt đầu.";

            if (km.LoaiKhuyenMai == "LOAI_PHONG")
            {
                if (dsLP.Count == 0) return "Khuyến mãi theo loại phòng phải có ít nhất 1 loại phòng.";
                if (dsLP.Any(x => x.PhanTramGiamGia <= 0 || x.PhanTramGiamGia > 100))
                    return "Phần trăm giảm giá phải từ > 0 đến 100%.";
            }
            else
            {
                if (dsHD.Count == 0) return "Khuyến mãi theo hóa đơn phải có ít nhất 1 mức giảm.";
                if (dsHD.Any(x => x.MucHoaDonToiThieu <= 0 || x.SoTienGiam <= 0))
                    return "Mức hóa đơn tối thiểu và số tiền giảm phải lớn hơn 0.";
            }
            return "";
        }

        private static string TinhTrangThai(DateTime batDau, DateTime ketThuc) =>
            DateTime.Now < batDau ? "CHUA_BAT_DAU"
            : DateTime.Now > ketThuc ? "DA_KET_THUC"
            : "DANG_HIEU_LUC";

        public string Add(CTKhuyenMaiDto km, List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            km.TenCTKM = km.TenCTKM.Trim();
            km.MoTa = string.IsNullOrWhiteSpace(km.MoTa) ? null : km.MoTa.Trim();
            string err = Validate(km, dsLP, dsHD);
            if (err != "") return err;

            km.TrangThai = TinhTrangThai(km.NgayBatDau, km.NgayKetThuc);
            km.MaCTKM = _dao.InsertFull(km, dsLP, dsHD);
            LoadData();
            return "";
        }

        public string Update(CTKhuyenMaiDto km, List<KMTheoLoaiPhongDto> dsLP, List<KMTheoHoaDonDto> dsHD)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            var cu = _ds.FirstOrDefault(x => x.MaCTKM == km.MaCTKM);
            if (cu == null) return "Không tìm thấy chương trình khuyến mãi.";
            if (cu.TrangThai == "DA_HUY") return "Không thể sửa chương trình đã hủy.";

            km.TenCTKM = km.TenCTKM.Trim();
            km.MoTa = string.IsNullOrWhiteSpace(km.MoTa) ? null : km.MoTa.Trim();
            string err = Validate(km, dsLP, dsHD);
            if (err != "") return err;

            km.TrangThai = TinhTrangThai(km.NgayBatDau, km.NgayKetThuc);
            _dao.UpdateFull(km, dsLP, dsHD);
            LoadData();
            return "";
        }

        public string Cancel(int maCTKM)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.Cancel(maCTKM))
                return "Chương trình đã được hủy trước đó.";

            LoadData();
            return "";
        }

        public string Delete(int maCTKM)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (_dao.HasReferences(maCTKM))
                return "Chương trình đã được áp dụng cho hóa đơn, không thể xóa. Hãy hủy chương trình.";

            _dao.Delete(maCTKM);
            LoadData();
            return "";
        }
    }
}
