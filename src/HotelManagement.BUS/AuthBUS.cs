using Microsoft.Data.SqlClient;
using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public class AuthBUS
    {
        private readonly NhanVienDAO _nhanVienDAO;

        public AuthBUS() => _nhanVienDAO = new NhanVienDAO();
        public AuthBUS(NhanVienDAO nhanVienDAO) => _nhanVienDAO = nhanVienDAO;

        public (bool Success, string Message, NhanVienDto? User) Login(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                return (false, "Vui lòng nhập tên đăng nhập!", null);

            if (string.IsNullOrEmpty(matKhau))
                return (false, "Vui lòng nhập mật khẩu!", null);

            try
            {
                var (nhanVien, matKhauHash) = _nhanVienDAO.GetAuthInfoByTenDangNhap(tenDangNhap.Trim());

                if (nhanVien == null)
                    return (false, "Tên đăng nhập không tồn tại trong hệ thống!", null);

                if (string.Equals(nhanVien.TrangThai, "KHOA", StringComparison.OrdinalIgnoreCase))
                    return (false, "Tài khoản của bạn đã bị KHÓA. Vui lòng liên hệ Quản trị viên để được hỗ trợ!", null);

                if (!string.Equals(nhanVien.TrangThai, "HOAT_DONG", StringComparison.OrdinalIgnoreCase))
                    return (false, "Tài khoản hiện đang không ở trạng thái hoạt động!", null);

                if (!PasswordHelper.VerifyPassword(matKhau, matKhauHash))
                    return (false, "Mật khẩu không chính xác!", null);

                AuthSession.SetCurrentUser(nhanVien);
                return (true, $"Đăng nhập thành công! Xin chào {nhanVien.HoTen}.", nhanVien);
            }
            catch (SqlException ex)
            {
                return (false, $"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", null);
            }
            catch (Exception ex)
            {
                return (false, $"Đã xảy ra lỗi hệ thống: {ex.Message}", null);
            }
        }

        public void Logout() => AuthSession.Logout();
    }
}
