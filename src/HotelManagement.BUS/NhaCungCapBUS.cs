using System.Text.RegularExpressions;
using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAO _dao = new();
        private List<NhaCungCapDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<NhaCungCapDto> GetAll() => _ds.ToList();

        public List<NhaCungCapDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaNCC.ToString().Contains(k) ||
                x.TenNCC.ToLower().Contains(k) ||
                (x.SoDienThoai ?? "").Contains(k) ||
                (x.Email ?? "").ToLower().Contains(k) ||
                (x.DiaChi ?? "").ToLower().Contains(k)).ToList();
        }

        private string Validate(NhaCungCapDto ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.TenNCC)) return "Tên nhà cung cấp không được để trống.";
            if (!string.IsNullOrWhiteSpace(ncc.SoDienThoai) && !Regex.IsMatch(ncc.SoDienThoai, @"^0\d{8,10}$"))
                return "Số điện thoại nhà cung cấp phải bắt đầu bằng 0 và gồm 9-11 chữ số.";
            if (!string.IsNullOrWhiteSpace(ncc.Email) && !ncc.Email.Contains('@'))
                return "Email không hợp lệ.";
            return "";
        }

        public string ValidateForAdd(NhaCungCapDto ncc)
        {
            ncc.TenNCC = (ncc.TenNCC ?? "").Trim();
            ncc.SoDienThoai = string.IsNullOrWhiteSpace(ncc.SoDienThoai) ? null : ncc.SoDienThoai.Trim();
            ncc.Email = string.IsNullOrWhiteSpace(ncc.Email) ? null : ncc.Email.Trim();
            ncc.DiaChi = string.IsNullOrWhiteSpace(ncc.DiaChi) ? null : ncc.DiaChi.Trim();
            return Validate(ncc);
        }

        public string Add(NhaCungCapDto ncc)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            string err = ValidateForAdd(ncc);
            if (err != "") return err;

            ncc.MaNCC = _dao.Insert(ncc);
            ncc.TrangThai = "DANG_HOP_TAC";
            ncc.NgayTao = DateTime.Now;
            _ds.Add(ncc);
            return "";
        }

        public string Update(NhaCungCapDto ncc)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            ncc.TenNCC = ncc.TenNCC.Trim();
            ncc.SoDienThoai = string.IsNullOrWhiteSpace(ncc.SoDienThoai) ? null : ncc.SoDienThoai.Trim();
            ncc.Email = string.IsNullOrWhiteSpace(ncc.Email) ? null : ncc.Email.Trim();
            ncc.DiaChi = string.IsNullOrWhiteSpace(ncc.DiaChi) ? null : ncc.DiaChi.Trim();

            string err = Validate(ncc);
            if (err != "") return err;

            var cu = _ds.FirstOrDefault(x => x.MaNCC == ncc.MaNCC);
            if (cu == null) return "Không tìm thấy nhà cung cấp.";

            _dao.Update(ncc);
            cu.TenNCC = ncc.TenNCC;
            cu.SoDienThoai = ncc.SoDienThoai;
            cu.Email = ncc.Email;
            cu.DiaChi = ncc.DiaChi;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.ChangeStatus(id, current, next))
                return "Trạng thái đã thay đổi. Vui lòng tải lại.";

            var cu = _ds.FirstOrDefault(x => x.MaNCC == id);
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
                return "Nhà cung cấp đã có vật tư hoặc phiếu nhập, không thể xóa. Hãy ngừng hợp tác.";

            _dao.Delete(id);
            _ds.RemoveAll(x => x.MaNCC == id);
            return "";
        }
    }
}
