using System.Data;
using System.Text.RegularExpressions;
using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAO _dao = new();
        private List<KhachHangDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<KhachHangDto> GetAll() => _ds.ToList();

        public List<KhachHangDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaKH.ToString().Contains(k) ||
                x.HoTen.ToLower().Contains(k) ||
                (x.SoDienThoai ?? "").Contains(k) ||
                (x.CCCD ?? "").Contains(k) ||
                (x.DiaChi ?? "").ToLower().Contains(k)).ToList();
        }

        private string Validate(KhachHangDto k)
        {
            if (string.IsNullOrWhiteSpace(k.HoTen)) return "Họ tên không được để trống.";
            if (k.HoTen.Length > 150) return "Họ tên tối đa 150 ký tự.";

            if (string.IsNullOrWhiteSpace(k.SoDienThoai)) return "Số điện thoại không được để trống.";
            if (!Regex.IsMatch(k.SoDienThoai, @"^0\d{9}$"))
                return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";

            if (_ds.Any(x => x.MaKH != k.MaKH && x.SoDienThoai == k.SoDienThoai))
                return "Số điện thoại đã thuộc về khách hàng khác.";

            if (!string.IsNullOrWhiteSpace(k.CCCD))
            {
                if (!Regex.IsMatch(k.CCCD, @"^\d{9,12}$"))
                    return "Số CCCD/CMND phải gồm 9 đến 12 chữ số.";
                if (_ds.Any(x => x.MaKH != k.MaKH && x.CCCD == k.CCCD))
                    return "Số CCCD đã thuộc về khách hàng khác.";
            }

            if (!string.IsNullOrWhiteSpace(k.DiaChi) && k.DiaChi.Length > 300)
                return "Địa chỉ tối đa 300 ký tự.";

            return "";
        }

        private static void Clean(KhachHangDto k)
        {
            k.HoTen = k.HoTen.Trim();
            k.SoDienThoai = k.SoDienThoai?.Trim();
            k.CCCD = string.IsNullOrWhiteSpace(k.CCCD) ? null : k.CCCD.Trim();
            k.DiaChi = string.IsNullOrWhiteSpace(k.DiaChi) ? null : k.DiaChi.Trim();
        }

        public string ValidateForAdd(KhachHangDto k)
        {
            Clean(k);
            return Validate(k);
        }

        public string Add(KhachHangDto k)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY, VaiTroConstants.LE_TAN) is string authErr)
                return authErr;

            string err = ValidateForAdd(k);
            if (err != "") return err;

            k.MaKH = _dao.Insert(k);
            k.DiemTichLuy = 0;
            k.TrangThai = "HOAT_DONG";
            k.NgayTao = DateTime.Now;
            _ds.Add(k);
            return "";
        }

        public string Update(KhachHangDto k)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY, VaiTroConstants.LE_TAN) is string authErr)
                return authErr;

            Clean(k);
            string err = Validate(k);
            if (err != "") return err;

            var cu = _ds.FirstOrDefault(x => x.MaKH == k.MaKH);
            if (cu == null) return "Không tìm thấy khách hàng.";

            _dao.Update(k);
            cu.HoTen = k.HoTen;
            cu.SoDienThoai = k.SoDienThoai;
            cu.CCCD = k.CCCD;
            cu.DiaChi = k.DiaChi;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public DataTable GetPointTransactions() => _dao.GetPointTransactions();

        public string ChangeStatus(int id, string current, string next)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.QUAN_LY) is string authErr)
                return authErr;

            if (!_dao.ChangeStatus(id, current, next))
                return "Dữ liệu đã thay đổi. Vui lòng chọn lại.";

            var cu = _ds.FirstOrDefault(x => x.MaKH == id);
            if (cu != null)
            {
                cu.TrangThai = next;
                cu.NgayCapNhat = DateTime.Now;
            }
            return "";
        }
    }
}
