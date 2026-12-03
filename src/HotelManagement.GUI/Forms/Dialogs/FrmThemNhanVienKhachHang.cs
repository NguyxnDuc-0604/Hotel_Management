using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Dialogs
{
    public class FrmThemNhanVien : Form
    {
        public FrmThemNhanVien(NhanVienBUS bus)
        {
            var dlg = this;
            Text = "Thêm nhân viên mới";
            Size = new Size(500, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtHoLot = new TextBox();
            var txtTen = new TextBox();
            var cboGT = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboGT.Items.AddRange(new object[] { "NAM", "NU", "KHONG_CONG_BO" });
            cboGT.SelectedIndex = 2;
            var txtSDT = new TextBox { MaxLength = 10 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            var txtDiaChi = new TextBox();
            var txtTenDN = new TextBox();
            var txtMK = new TextBox { PasswordChar = '●' };
            var cboVaiTro = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new object[] { VaiTroConstants.ADMIN, VaiTroConstants.QUAN_LY, VaiTroConstants.LE_TAN, VaiTroConstants.NHAN_VIEN_KHO });
            cboVaiTro.SelectedIndex = 2;

            int y = 16;
            AddDialogHelper.AddField(body, "Họ lót", true, y, txtHoLot); y += 40;
            AddDialogHelper.AddField(body, "Tên", true, y, txtTen); y += 40;
            AddDialogHelper.AddField(body, "Giới tính", false, y, cboGT); y += 40;
            AddDialogHelper.AddField(body, "Số điện thoại", false, y, txtSDT); y += 40;
            AddDialogHelper.AddField(body, "Địa chỉ", false, y, txtDiaChi); y += 40;
            AddDialogHelper.AddField(body, "Tên đăng nhập", true, y, txtTenDN); y += 40;
            AddDialogHelper.AddField(body, "Mật khẩu", true, y, txtMK); y += 40;
            AddDialogHelper.AddField(body, "Vai trò", true, y, cboVaiTro);

            Controls.Add(body);
            AddDialogHelper.AddFooter(dlg, () =>
            {
                var nv = new NhanVienDto
                {
                    HoLot = txtHoLot.Text,
                    Ten = txtTen.Text,
                    GioiTinh = cboGT.SelectedItem?.ToString() ?? "KHONG_CONG_BO",
                    SoDienThoai = txtSDT.Text,
                    DiaChi = txtDiaChi.Text,
                    TenDangNhap = txtTenDN.Text,
                    VaiTro = cboVaiTro.SelectedItem?.ToString() ?? VaiTroConstants.LE_TAN
                };
                string err = bus.Add(nv, txtMK.Text);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }, "Thêm mới");
        }
    }

    public class FrmThemKhachHang : Form
    {
        public KhachHangDto? AddedCustomer { get; private set; }

        public FrmThemKhachHang(KhachHangBUS bus)
        {
            Text = "Thêm khách hàng mới";
            Size = new Size(500, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(236, 240, 241);
            Font = new Font("Segoe UI", 10F);

            var body = AddDialogHelper.CreateBodyPanel();
            var txtHoTen = new TextBox();
            var txtSDT = new TextBox { MaxLength = 10 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            var txtCCCD = new TextBox { MaxLength = 12 };
            txtCCCD.KeyPress += AddDialogHelper.DigitsOnly;
            var txtDiaChi = new TextBox();

            int y = 18;
            AddDialogHelper.AddField(body, "Họ tên", true, y, txtHoTen); y += 42;
            AddDialogHelper.AddField(body, "Số điện thoại", true, y, txtSDT); y += 42;
            AddDialogHelper.AddField(body, "CCCD / CMND", false, y, txtCCCD); y += 42;
            AddDialogHelper.AddField(body, "Địa chỉ", false, y, txtDiaChi);

            Controls.Add(body);
            AddDialogHelper.AddFooter(this, () =>
            {
                var kh = new KhachHangDto
                {
                    HoTen = txtHoTen.Text,
                    SoDienThoai = txtSDT.Text,
                    CCCD = txtCCCD.Text,
                    DiaChi = txtDiaChi.Text
                };
                string err = bus.Add(kh);
                if (err != "")
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AddedCustomer = kh;
                DialogResult = DialogResult.OK;
                Close();
            }, "Thêm khách");
        }
    }
}
