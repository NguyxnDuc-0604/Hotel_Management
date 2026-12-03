using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class LoaiPhongBUS
    {
        private readonly LoaiPhongDAO _dao = new();
        private List<LoaiPhongDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<LoaiPhongDto> GetAll() => _ds.ToList();

        public List<LoaiPhongDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaLoaiPhong.ToString().Contains(k) ||
                x.TenLoaiPhong.ToLower().Contains(k) ||
                (x.MoTa ?? "").ToLower().Contains(k)).ToList();
        }

        private string Validate(LoaiPhongDto lp)
        {
            if (string.IsNullOrWhiteSpace(lp.TenLoaiPhong)) return "Tên loại phòng không được để trống.";
            if (_ds.Any(x => x.MaLoaiPhong != lp.MaLoaiPhong &&
                x.TenLoaiPhong.Equals(lp.TenLoaiPhong.Trim(), StringComparison.OrdinalIgnoreCase)))
                return "Tên loại phòng đã tồn tại.";
            if (lp.GiaTheoDem <= 0) return "Giá theo đêm phải lớn hơn 0.";
            if (lp.GiaTheoGio < 0) return "Giá theo giờ không được âm.";
            if (lp.SoNguoiToiDa <= 0) return "Số người tối đa phải lớn hơn 0.";
            return "";
        }

        public string ValidateForAdd(LoaiPhongDto lp)
        {
            lp.TenLoaiPhong = (lp.TenLoaiPhong ?? "").Trim();
            lp.MoTa = string.IsNullOrWhiteSpace(lp.MoTa) ? null : lp.MoTa.Trim();
            return Validate(lp);
        }

        public string Add(LoaiPhongDto lp)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            string err = ValidateForAdd(lp);
            if (err != "") return err;

            lp.MaLoaiPhong = _dao.Insert(lp);
            lp.TrangThai = "HOAT_DONG";
            lp.NgayTao = DateTime.Now;
            _ds.Add(lp);
            return "";
        }

        public string Update(LoaiPhongDto lp)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            lp.TenLoaiPhong = lp.TenLoaiPhong.Trim();
            lp.MoTa = string.IsNullOrWhiteSpace(lp.MoTa) ? null : lp.MoTa.Trim();
            string err = Validate(lp);
            if (err != "") return err;

            var cu = _ds.FirstOrDefault(x => x.MaLoaiPhong == lp.MaLoaiPhong);
            if (cu == null) return "Không tìm thấy loại phòng.";

            _dao.Update(lp);
            cu.TenLoaiPhong = lp.TenLoaiPhong;
            cu.GiaTheoDem = lp.GiaTheoDem;
            cu.GiaTheoGio = lp.GiaTheoGio;
            cu.SoNguoiToiDa = lp.SoNguoiToiDa;
            cu.MoTa = lp.MoTa;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.ChangeStatus(id, current, next))
                return "Trạng thái đã thay đổi. Vui lòng chọn lại.";

            var cu = _ds.FirstOrDefault(x => x.MaLoaiPhong == id);
            if (cu != null)
            {
                cu.TrangThai = next;
                cu.NgayCapNhat = DateTime.Now;
            }
            return "";
        }

        public string Delete(int id)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (_dao.HasPhong(id))
                return "Loại phòng đang có phòng trực thuộc, không thể xóa. Hãy ngừng hoạt động.";

            _dao.Delete(id);
            _ds.RemoveAll(x => x.MaLoaiPhong == id);
            return "";
        }
    }
}
