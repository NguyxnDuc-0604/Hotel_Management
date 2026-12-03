using System.Text.RegularExpressions;
using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAO _dao = new();
        private List<NhanVienDto> _ds = new();

        public void LoadData() => _ds = _dao.GetAll();
        public List<NhanVienDto> GetAll() => _ds.ToList();

        public List<NhanVienDto> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _ds.ToList();
            string k = keyword.Trim().ToLower();
            return _ds.Where(x =>
                x.MaNV.ToString().Contains(k) ||
                x.HoTen.ToLower().Contains(k) ||
                x.TenDangNhap.ToLower().Contains(k) ||
                (x.SoDienThoai ?? "").Contains(k) ||
                x.TenVaiTroHienThi.ToLower().Contains(k)).ToList();
        }

        private string Validate(NhanVienDto nv, string? rawPassword, bool isAdd)
        {
            if (string.IsNullOrWhiteSpace(nv.HoLot)) return "Họ lót không được để trống.";
            if (string.IsNullOrWhiteSpace(nv.Ten)) return "Tên không được để trống.";
            if (string.IsNullOrWhiteSpace(nv.TenDangNhap)) return "Tên đăng nhập không được để trống.";
            if (nv.TenDangNhap.Contains(' ')) return "Tên đăng nhập không được chứa khoảng trắng.";
            if (_ds.Any(x => x.MaNV != nv.MaNV && x.TenDangNhap.Equals(nv.TenDangNhap, StringComparison.OrdinalIgnoreCase)))
                return "Tên đăng nhập đã tồn tại.";

            if (!string.IsNullOrWhiteSpace(nv.SoDienThoai) && !Regex.IsMatch(nv.SoDienThoai, @"^0\d{9}$"))
                return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";

            if (isAdd && string.IsNullOrEmpty(rawPassword))
                return "Mật khẩu không được để trống khi thêm mới.";
            if (!string.IsNullOrEmpty(rawPassword) && rawPassword.Length < 4)
                return "Mật khẩu phải có ít nhất 4 ký tự.";

            return "";
        }

        private static void Clean(NhanVienDto nv)
        {
            nv.HoLot = nv.HoLot.Trim();
            nv.Ten = nv.Ten.Trim();
            nv.TenDangNhap = nv.TenDangNhap.Trim();
            nv.SoDienThoai = string.IsNullOrWhiteSpace(nv.SoDienThoai) ? null : nv.SoDienThoai.Trim();
            nv.DiaChi = string.IsNullOrWhiteSpace(nv.DiaChi) ? null : nv.DiaChi.Trim();
        }

        public string ValidateForAdd(NhanVienDto nv, string rawPassword)
        {
            Clean(nv);
            nv.GioiTinh = string.IsNullOrWhiteSpace(nv.GioiTinh) ? "KHONG_CONG_BO" : nv.GioiTinh.Trim().ToUpperInvariant();
            if (nv.GioiTinh is not ("NAM" or "NU" or "KHONG_CONG_BO"))
                return "Giới tính phải là NAM, NU hoặc KHONG_CONG_BO.";
            nv.VaiTro = string.IsNullOrWhiteSpace(nv.VaiTro) ? VaiTroConstants.LE_TAN : nv.VaiTro.Trim().ToUpperInvariant();
            if (nv.VaiTro is not (VaiTroConstants.ADMIN or VaiTroConstants.QUAN_LY or VaiTroConstants.LE_TAN or VaiTroConstants.NHAN_VIEN_KHO))
                return "Vai trò không hợp lệ (ADMIN, QUAN_LY, LE_TAN, NHAN_VIEN_KHO).";
            return Validate(nv, rawPassword, isAdd: true);
        }

        public string Add(NhanVienDto nv, string rawPassword)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.ADMIN) is string authErr)
                return authErr;

            string err = ValidateForAdd(nv, rawPassword);
            if (err != "") return err;

            string hash = PasswordHelper.HashPassword(rawPassword);
            nv.MaNV = _dao.Insert(nv, hash);
            nv.TrangThai = "HOAT_DONG";
            nv.NgayTao = DateTime.Now;
            _ds.Add(nv);
            return "";
        }

        public string Update(NhanVienDto nv, string? newRawPassword)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.ADMIN) is string authErr)
                return authErr;

            Clean(nv);
            string err = Validate(nv, newRawPassword, isAdd: false);
            if (err != "") return err;

            var cu = _ds.FirstOrDefault(x => x.MaNV == nv.MaNV);
            if (cu == null) return "Không tìm thấy nhân viên.";

            string? hash = string.IsNullOrEmpty(newRawPassword) ? null : PasswordHelper.HashPassword(newRawPassword);
            _dao.Update(nv, hash);

            cu.HoLot = nv.HoLot;
            cu.Ten = nv.Ten;
            cu.GioiTinh = nv.GioiTinh;
            cu.SoDienThoai = nv.SoDienThoai;
            cu.DiaChi = nv.DiaChi;
            cu.TenDangNhap = nv.TenDangNhap;
            cu.VaiTro = nv.VaiTro;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public string ToggleTrangThai(int maNV)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.ADMIN) is string authErr)
                return authErr;

            if (AuthSession.CurrentUser?.MaNV == maNV)
                return "Không thể tự khóa tài khoản đang đăng nhập.";

            var cu = _ds.FirstOrDefault(x => x.MaNV == maNV);
            if (cu == null) return "Không tìm thấy nhân viên.";

            string next = cu.TrangThai == "HOAT_DONG" ? "KHOA" : "HOAT_DONG";
            if (!_dao.ChangeStatus(maNV, cu.TrangThai, next))
                return "Trạng thái đã thay đổi. Vui lòng tải lại dữ liệu.";

            cu.TrangThai = next;
            cu.NgayCapNhat = DateTime.Now;
            return "";
        }

        public string Delete(int maNV)
        {
            if (AuthSession.ValidateActiveUser(VaiTroConstants.ADMIN) is string authErr)
                return authErr;

            if (AuthSession.CurrentUser?.MaNV == maNV)
                return "Không thể tự xóa tài khoản đang đăng nhập.";

            if (_dao.HasReferences(maNV))
                return "Nhân viên đã phát sinh nghiệp vụ (đặt phòng / hóa đơn / phiếu nhập), không thể xóa. Hãy khóa tài khoản.";

            _dao.Delete(maNV);
            _ds.RemoveAll(x => x.MaNV == maNV);
            return "";
        }
    }
}
