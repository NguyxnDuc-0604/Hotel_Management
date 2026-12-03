using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class DatPhongBUS
    {
        private readonly DatPhongDAO _dao = new();
        private readonly PhongBUS _phong = new();
        private readonly KhachHangBUS _kh = new();
        private List<DatPhongDto> _ds = new();

        public void LoadData()
        {
            _ds = _dao.GetAll();
            _phong.LoadData();
            _kh.LoadData();
        }

        public List<DatPhongDto> GetAll() => _ds.ToList();
        public List<PhongDto> SearchPhongTrong(string kw) =>
            _phong.Search(kw).Where(x => x.TrangThai == "TRONG").ToList();
        public List<KhachHangDto> SearchKhachHang(string kw) =>
            _kh.Search(kw).Where(x => x.TrangThai == "HOAT_DONG").ToList();
        public PhongDto? TimPhong(int maPhong) => _phong.GetAll().FirstOrDefault(x => x.MaPhong == maPhong);
        public KhachHangDto? TimKhachHang(int maKH) => _kh.GetAll().FirstOrDefault(x => x.MaKH == maKH);

        public string CreateBooking(DatPhongDto dp, bool nhanPhongNgay)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.LE_TAN, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (dp.MaKH <= 0) return "Hãy chọn khách hàng.";
            if (dp.MaPhong <= 0) return "Hãy chọn phòng.";
            if (dp.NgayTraPhongDuKien.Date <= dp.NgayNhanPhongDuKien.Date)
                return "Ngày trả phòng dự kiến phải sau ngày nhận phòng.";
            if (dp.SoNguoi <= 0) return "Số người phải lớn hơn 0.";
            if (dp.TienCoc < 0) return "Tiền cọc không được âm.";

            var kh = TimKhachHang(dp.MaKH);
            if (kh == null || kh.TrangThai != "HOAT_DONG")
                return "Khách hàng không tồn tại hoặc đã bị khóa.";

            var p = TimPhong(dp.MaPhong);
            if (p == null) return "Phòng không tồn tại.";
            if (p.TrangThai != "TRONG") return $"Phòng {p.SoPhong} hiện không ở trạng thái TRỐNG ({p.TrangThai}).";
            if (dp.SoNguoi > p.SoNguoiToiDa)
                return $"Phòng {p.SoPhong} chỉ chứa tối đa {p.SoNguoiToiDa} người.";

            dp.MaNV = AuthSession.CurrentUser!.MaNV;
            dp.MaDP = _dao.Insert(dp, nhanPhongNgay);
            LoadData();
            return "";
        }

        public string CheckIn(int maDP)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.LE_TAN, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            var dp = _ds.FirstOrDefault(x => x.MaDP == maDP);
            if (dp == null) return "Không tìm thấy phiếu đặt phòng.";
            if (dp.TrangThai != "DA_DAT") return "Chỉ có thể nhận phòng cho phiếu đang ở trạng thái ĐÃ ĐẶT (DA_DAT).";

            _dao.CheckIn(dp.MaDP, dp.MaPhong);
            LoadData();
            return "";
        }

        public string CancelBooking(int maDP)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.LE_TAN, VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            var dp = _ds.FirstOrDefault(x => x.MaDP == maDP);
            if (dp == null) return "Không tìm thấy phiếu đặt phòng.";
            if (dp.TrangThai != "DA_DAT") return "Chỉ có thể hủy phiếu đặt phòng chưa nhận phòng (DA_DAT).";

            _dao.CancelBooking(dp.MaDP, dp.MaPhong);
            LoadData();
            return "";
        }
    }
}
