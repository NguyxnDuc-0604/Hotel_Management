using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class PhongBUS
    {
        private readonly PhongDAO _dao = new();
        private readonly LoaiPhongBUS _lpBus = new();
        private List<PhongDto> _ds = new();

        public void LoadData()
        {
            _ds = _dao.GetAll();
            _lpBus.LoadData();
        }

        public List<PhongDto> GetAll() => _ds.ToList();

        public List<LoaiPhongDto> GetLoaiPhong() =>
            _lpBus.GetAll().Where(x => x.TrangThai == "HOAT_DONG").ToList();

        public List<LoaiPhongDto> GetAllLoaiPhong() => _lpBus.GetAll();

        public List<PhongDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaPhong.ToString().Contains(k) ||
                x.SoPhong.ToLower().Contains(k) ||
                x.TenLoaiPhong.ToLower().Contains(k) ||
                x.TrangThai.ToLower().Contains(k) ||
                ($"tầng {x.Tang}").Contains(k)).ToList();
        }

        private string Validate(PhongDto p)
        {
            if (string.IsNullOrWhiteSpace(p.SoPhong)) return "Số phòng không được để trống.";
            if (p.Tang <= 0) return "Tầng phải lớn hơn 0.";
            if (p.MaLoaiPhong <= 0) return "Hãy chọn loại phòng.";
            if (_ds.Any(x => x.MaPhong != p.MaPhong &&
                x.SoPhong.Equals(p.SoPhong.Trim(), StringComparison.OrdinalIgnoreCase)))
                return "Số phòng đã tồn tại.";
            return "";
        }

        public string ValidateForAdd(PhongDto p)
        {
            p.SoPhong = (p.SoPhong ?? "").Trim();
            p.GhiChu = string.IsNullOrWhiteSpace(p.GhiChu) ? null : p.GhiChu.Trim();
            p.TrangThai = string.IsNullOrWhiteSpace(p.TrangThai) ? "TRONG" : p.TrangThai.Trim().ToUpperInvariant();
            if (p.TrangThai is not ("TRONG" or "DA_DAT" or "DANG_THUE" or "BAO_TRI" or "NGUNG_HOAT_DONG"))
                return "Trạng thái phòng không hợp lệ (TRONG, BAO_TRI, NGUNG_HOAT_DONG).";
            return Validate(p);
        }

        public string Add(PhongDto p)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            string err = ValidateForAdd(p);
            if (err != "") return err;

            p.MaPhong = _dao.Insert(p);
            LoadData();
            return "";
        }

        public string Update(PhongDto p)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            p.SoPhong = p.SoPhong.Trim();
            p.GhiChu = string.IsNullOrWhiteSpace(p.GhiChu) ? null : p.GhiChu.Trim();
            string err = Validate(p);
            if (err != "") return err;

            if (!_ds.Any(x => x.MaPhong == p.MaPhong)) return "Không tìm thấy phòng.";

            _dao.Update(p);
            LoadData();
            return "";
        }

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY, VaiTroConstants.LE_TAN) is string authErr)
                return authErr;

            if (current is "DANG_THUE" or "DA_DAT")
                return "Phòng đang có khách đặt hoặc đang thuê, không thể đổi trạng thái trực tiếp tại đây.";

            if (!_dao.ChangeStatus(id, current, next))
                return "Trạng thái phòng đã thay đổi. Vui lòng tải lại.";

            var cu = _ds.FirstOrDefault(x => x.MaPhong == id);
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

            if (_dao.HasReferences(id))
                return "Phòng đã phát sinh đặt phòng hoặc hóa đơn, không thể xóa. Hãy chuyển sang NGUNG_HOAT_DONG.";

            _dao.Delete(id);
            _ds.RemoveAll(x => x.MaPhong == id);
            return "";
        }
    }
}
