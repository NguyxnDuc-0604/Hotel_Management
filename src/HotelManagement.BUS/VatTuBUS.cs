using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public enum MucTonKho
    {
        DuHang,
        SapHet,
        HetHang
    }

    public class VatTuBUS
    {
        private readonly VatTuDAO _dao = new();
        private readonly NhaCungCapBUS _nccBus = new();
        private List<VatTuDto> _ds = new();

        public void LoadData()
        {
            _ds = _dao.GetAll();
            _nccBus.LoadData();
            new ThamSoBUS().LoadData();
        }

        public List<VatTuDto> GetAll() => _ds.ToList();
        public List<NhaCungCapDto> GetNhaCungCap() => _nccBus.GetAll();

        public static MucTonKho GetMucTon(int soLuongTon)
        {
            if (soLuongTon <= 0) return MucTonKho.HetHang;
            int nguong = (int)ThamSoBUS.GetValue("NGUONG_TON_KHO", 15);
            return soLuongTon <= nguong ? MucTonKho.SapHet : MucTonKho.DuHang;
        }

        public List<VatTuDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaVT.ToString().Contains(k) ||
                x.TenVT.ToLower().Contains(k) ||
                x.TenNCC.ToLower().Contains(k) ||
                x.DonViTinh.ToLower().Contains(k)).ToList();
        }

        private string Validate(VatTuDto vt)
        {
            if (string.IsNullOrWhiteSpace(vt.TenVT)) return "Tên vật tư không được để trống.";
            if (string.IsNullOrWhiteSpace(vt.DonViTinh)) return "Đơn vị tính không được để trống.";
            if (vt.MaNCC <= 0) return "Hãy chọn nhà cung cấp.";
            if (vt.DonGiaNhapThoaThuan < 0) return "Đơn giá nhập thỏa thuận không được âm.";
            return "";
        }

        public string ValidateForAdd(VatTuDto vt)
        {
            vt.TenVT = (vt.TenVT ?? "").Trim();
            vt.DonViTinh = (vt.DonViTinh ?? "").Trim();
            return Validate(vt);
        }

        public string Add(VatTuDto vt)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            string err = ValidateForAdd(vt);
            if (err != "") return err;

            vt.MaVT = _dao.Insert(vt);
            LoadData();
            return "";
        }

        public string Update(VatTuDto vt)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            vt.TenVT = vt.TenVT.Trim();
            vt.DonViTinh = vt.DonViTinh.Trim();
            string err = Validate(vt);
            if (err != "") return err;

            if (!_ds.Any(x => x.MaVT == vt.MaVT)) return "Không tìm thấy vật tư.";

            _dao.Update(vt);
            LoadData();
            return "";
        }

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.ChangeStatus(id, current, next))
                return "Trạng thái đã thay đổi. Vui lòng chọn lại.";

            var cu = _ds.FirstOrDefault(x => x.MaVT == id);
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
                return "Vật tư đã có trong phiếu nhập, không thể xóa. Hãy ngừng sử dụng.";

            _dao.Delete(id);
            _ds.RemoveAll(x => x.MaVT == id);
            return "";
        }
    }
}
