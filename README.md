# Hệ Thống Quản Lý Khách Sạn (HotelManagement)

Ứng dụng Windows Forms (.NET 8) xây dựng theo kiến trúc **3 lớp (3-Layer Architecture)**: `Dtos` — `DAO` — `BUS` — `GUI`, sử dụng cơ sở dữ liệu **SQL Server** (`Microsoft.Data.SqlClient`).

## Cấu trúc thư mục

- `database/1_CreateDB.sql`: Tạo CSDL `HotelManagement` gồm 17 bảng, khóa ngoại và ràng buộc dữ liệu.
- `database/2_MockData.sql`: Nạp dữ liệu mẫu cho 4 vai trò nhân viên, phòng, loại phòng, dịch vụ, vật tư, đặt phòng, khuyến mãi, phiếu nhập, hóa đơn và giao dịch điểm.
- `src/HotelManagement.Dtos`: Các lớp đối tượng truyền dữ liệu (DTO) và hằng số vai trò.
- `src/HotelManagement.DAO`: Tầng truy xuất dữ liệu SQL Server (`MyConnection` và các DAO sử dụng transaction an toàn).
- `src/HotelManagement.BUS`: Tầng xử lý nghiệp vụ, kiểm tra hợp lệ, phân quyền (`AuthSession`), tính khuyến mãi, tích điểm, thống kê.
- `src/HotelManagement.GUI`: Giao diện WinForms gồm `FormLogin`, `HomeForm` (Dashboard), `MainForm` (Sidebar theo vai trò) và các màn hình nghiệp vụ, xuất hóa đơn PDF và báo cáo Excel (`.xlsx`) / PDF.

## Vai trò & Tài khoản kiểm thử (Mật khẩu: `123456`)

- **Admin**: `admin` — Quản lý nhân viên, cấu hình tham số hệ thống (`TY_LE_VAT`, `TIEN_MOI_DIEM`, `GIA_TRI_DIEM`, `NGUONG_TON_KHO`).
- **Quản lý khách sạn**: `quanly1` — Quản lý phòng, loại phòng, dịch vụ & minibar, nhà cung cấp, vật tư, khuyến mãi, khách hàng & tích điểm, giám sát nhập kho, giám sát hóa đơn, báo cáo thống kê.
- **Lễ tân**: `letan1` — Lập hóa đơn & thanh toán (POS), quản lý đặt phòng / check-in, tra cứu phòng & giá, khách hàng thân thiết, lịch sử hóa đơn trong ca.
- **Nhân viên kho**: `kho1` — Lập phiếu nhập vật tư, danh sách phiếu nhập, tra cứu nhà cung cấp, kiểm tra tồn kho vật tư.

## Hướng dẫn chạy

1. Mở SQL Server Management Studio (SSMS) hoặc `sqlcmd`, chạy lần lượt `database/1_CreateDB.sql` và `database/2_MockData.sql`.
2. Kiểm tra chuỗi kết nối trong `src/HotelManagement.DAO/MyConnection.cs` (mặc định `Server=localhost;Database=HotelManagement;Integrated Security=True;TrustServerCertificate=True;`).
3. Build và chạy `HotelManagement.GUI` bằng Visual Studio hoặc `dotnet run --project src/HotelManagement.GUI`.
