using HotelManagement.DAO;
using HotelManagement.Dtos;

namespace HotelManagement.BUS
{
    public static class AuthSession
    {
        public static NhanVienDto? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.VaiTro == VaiTroConstants.ADMIN;
        public static bool IsQuanLy => CurrentUser?.VaiTro == VaiTroConstants.QUAN_LY;
        public static bool IsLeTan => CurrentUser?.VaiTro == VaiTroConstants.LE_TAN;
        public static bool IsNhanVienKho => CurrentUser?.VaiTro == VaiTroConstants.NHAN_VIEN_KHO;

        public static void SetCurrentUser(NhanVienDto user) => CurrentUser = user;

        public static void Logout() => CurrentUser = null;

        public static string? ValidateActiveUser(params string[] allowedRoles)
        {
            if (CurrentUser == null)
                return "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.";

            var dbUser = new NhanVienDAO().GetById(CurrentUser.MaNV);
            if (dbUser == null || dbUser.TrangThai != "HOAT_DONG")
                return "Tài khoản của bạn đã bị khóa hoặc không tồn tại. Vui lòng đăng nhập lại.";

            CurrentUser = dbUser;
            if (allowedRoles.Length > 0 && !allowedRoles.Contains(dbUser.VaiTro))
                return "Bạn không có quyền thực hiện thao tác này.";

            return null;
        }
    }
}
