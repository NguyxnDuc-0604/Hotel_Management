using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Admin;
using HotelManagement.GUI.Forms.Kho;
using HotelManagement.GUI.Forms.LeTan;
using HotelManagement.GUI.Forms.QuanLy;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms
{
    public partial class MainForm : Form
    {
        private readonly NhanVienDto _currentUser;
        private readonly string? _initialFeatureId;
        private Button? _activeMenuButton;
        private readonly Dictionary<string, Button> _menuButtonsById = new();

        public bool IsLoggedOut { get; private set; } = false;

        public MainForm(NhanVienDto currentUser, string? initialFeatureId = null)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _initialFeatureId = initialFeatureId;
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            SetupRoleBasedInterface();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!string.IsNullOrWhiteSpace(_initialFeatureId))
                ActivateFeature(_initialFeatureId);
        }

        private void SetupRoleBasedInterface()
        {
            lblUserName.Text = $"{_currentUser.HoTen} (@{_currentUser.TenDangNhap})";
            lblRoleBadge.Text = _currentUser.TenVaiTroHienThi.ToUpper();

            Color roleColor = _currentUser.VaiTro switch
            {
                VaiTroConstants.ADMIN => Color.FromArgb(185, 28, 28),
                VaiTroConstants.QUAN_LY => Color.FromArgb(51, 65, 85),
                VaiTroConstants.LE_TAN => UiTheme.EmeraldPrimary,
                VaiTroConstants.NHAN_VIEN_KHO => UiTheme.GoldButton,
                _ => UiTheme.MutedText
            };

            lblRoleBadge.BackColor = roleColor;
            this.Text = $"Grand Horizon Hotel PMS - {_currentUser.TenVaiTroHienThi} - {_currentUser.HoTen}";

            btnReturnHome.MouseEnter += (_, _) => btnReturnHome.BackColor = UiTheme.GoldButtonHover;
            btnReturnHome.MouseLeave += (_, _) => btnReturnHome.BackColor = UiTheme.GoldButton;

            BuildSidebarMenu();

            if (!string.IsNullOrWhiteSpace(_initialFeatureId))
                ActivateFeature(_initialFeatureId);
            else
                ShowWelcomeDashboard();
        }

        private void BuildSidebarMenu()
        {
            pnlMenuContainer.Controls.Clear();
            _menuButtonsById.Clear();

            var menuItems = GetMenuItemsForRole(_currentUser.VaiTro);
            int yPos = 10;
            foreach (var item in menuItems)
            {
                Button btn = new Button
                {
                    Text = $"  {item.Icon}  {item.Title}",
                    Location = new Point(10, yPos),
                    Size = new Size(230, 42),
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 0 },
                    BackColor = UiTheme.CharcoalSidebar,
                    ForeColor = Color.FromArgb(226, 232, 240),
                    Font = new Font("Segoe UI", 9.5F),
                    TextAlign = ContentAlignment.MiddleLeft,
                    UseMnemonic = false,
                    Cursor = Cursors.Hand,
                    Tag = item
                };

                btn.MouseEnter += (_, _) =>
                {
                    if (btn != _activeMenuButton) btn.BackColor = UiTheme.CharcoalHover;
                };
                btn.MouseLeave += (_, _) =>
                {
                    if (btn != _activeMenuButton) btn.BackColor = UiTheme.CharcoalSidebar;
                };
                btn.Click += (_, _) =>
                {
                    SetActiveMenuButton(btn);
                    item.Action();
                };

                pnlMenuContainer.Controls.Add(btn);
                _menuButtonsById[item.Id] = btn;
                yPos += 48;
            }
        }

        private List<RoleMenuItem> GetMenuItemsForRole(string vaiTro)
        {
            var list = new List<RoleMenuItem>();

            switch (vaiTro)
            {
                case VaiTroConstants.ADMIN:
                    list.Add(new RoleMenuItem("NV", "Quản lý nhân viên", "👤", () => OpenChildForm(new FrmNhanVien())));
                    list.Add(new RoleMenuItem("PARAM", "Bảng tham số hệ thống", "⚙️", () => OpenChildForm(new FrmThamSo())));
                    break;

                case VaiTroConstants.QUAN_LY:
                    list.Add(new RoleMenuItem("PHONG", "Quản lý phòng", "🛏️", () => OpenChildForm(new FrmPhong())));
                    list.Add(new RoleMenuItem("LOAI_PHONG", "Quản lý loại phòng", "🏨", () => OpenChildForm(new FrmLoaiPhong())));
                    list.Add(new RoleMenuItem("DICH_VU", "Dịch vụ & Minibar", "🛎️", () => OpenChildForm(new FrmDichVu())));
                    list.Add(new RoleMenuItem("VAT_TU", "Vật tư khách sạn", "🧴", () => OpenChildForm(new FrmVatTu())));
                    list.Add(new RoleMenuItem("NCC", "Nhà cung cấp", "🏢", () => OpenChildForm(new FrmNhaCungCap())));
                    list.Add(new RoleMenuItem("KM", "Quản lý khuyến mãi", "🎁", () => OpenChildForm(new FrmKhuyenMai())));
                    list.Add(new RoleMenuItem("KH", "Khách hàng & Tích điểm", "👥", () => OpenChildForm(new FrmKhachHang())));
                    list.Add(new RoleMenuItem("GS_NHAP", "Giám sát nhập kho", "📦", () => OpenChildForm(new FrmDanhSachPhieuNhap())));
                    list.Add(new RoleMenuItem("GS_BAN", "Giám sát hóa đơn", "🧾", () => OpenChildForm(new FrmDanhSachHoaDon(monitoring: true))));
                    list.Add(new RoleMenuItem("THONG_KE", "Báo cáo & Thống kê", "📊", () => OpenChildForm(new FrmThongKe())));
                    break;

                case VaiTroConstants.LE_TAN:
                    list.Add(new RoleMenuItem("POS", "Trả phòng & Hóa đơn", "🛎️", () => OpenChildForm(new FrmLeTan())));
                    list.Add(new RoleMenuItem("DAT_PHONG", "Đặt & Nhận phòng", "🔑", () => OpenChildForm(new FrmDatPhong())));
                    list.Add(new RoleMenuItem("TRA_CUU_PHONG", "Tra cứu phòng & Giá", "🔍", () => OpenChildForm(new FrmTraCuuPhong())));
                    list.Add(new RoleMenuItem("QL_KH", "Khách hàng thân thiết", "👥", () => OpenChildForm(new FrmKhachHang())));
                    list.Add(new RoleMenuItem("HD_CA", "Lịch sử hóa đơn", "🧾", () => OpenChildForm(new FrmDanhSachHoaDon())));
                    break;

                case VaiTroConstants.NHAN_VIEN_KHO:
                    list.Add(new RoleMenuItem("LAP_PN", "Lập phiếu nhập VT", "📥", () => OpenChildForm(new FrmNhapVatTu())));
                    list.Add(new RoleMenuItem("DS_PN", "Danh sách phiếu nhập", "📋", () => OpenChildForm(new FrmXemPhieuNhap())));
                    list.Add(new RoleMenuItem("TRA_CUU_NCC", "Tra cứu nhà cung cấp", "🏭", () => OpenChildForm(new FrmXemNhaCungCap())));
                    list.Add(new RoleMenuItem("TON_KHO", "Kiểm tra tồn kho", "📦", () => OpenChildForm(new FrmKiemTraTon())));
                    break;
            }

            return list;
        }

        public void ActivateFeature(string featureId)
        {
            if (string.IsNullOrWhiteSpace(featureId))
            {
                ShowWelcomeDashboard();
                return;
            }

            if (_menuButtonsById.TryGetValue(featureId, out var targetBtn) && targetBtn.Tag is RoleMenuItem item)
            {
                SetActiveMenuButton(targetBtn);
                item.Action();
            }
            else
            {
                ShowWelcomeDashboard();
            }
        }

        private void SetActiveMenuButton(Button btn)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = UiTheme.CharcoalSidebar;
                _activeMenuButton.ForeColor = Color.FromArgb(226, 232, 240);
                _activeMenuButton.Font = new Font("Segoe UI", 9.5F);
            }

            _activeMenuButton = btn;
            _activeMenuButton.BackColor = UiTheme.EmeraldPrimary;
            _activeMenuButton.ForeColor = Color.White;
            _activeMenuButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void ShowWelcomeDashboard()
        {
            if (pnlContent.Tag is Form oldForm)
            {
                oldForm.Close();
                oldForm.Dispose();
                pnlContent.Tag = null;
            }

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(pnlWelcomeCard);
            pnlWelcomeCard.BringToFront();
        }

        public void OpenChildForm(Form childForm)
        {
            if (pnlContent.Tag is Form oldForm)
            {
                oldForm.Close();
                oldForm.Dispose();
            }

            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void BtnReturnHome_Click(object? sender, EventArgs e)
        {
            IsLoggedOut = false;
            this.Close();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                IsLoggedOut = true;
                this.Close();
            }
        }

        private class RoleMenuItem
        {
            public string Id { get; }
            public string Title { get; }
            public string Icon { get; }
            public Action Action { get; }

            public RoleMenuItem(string id, string title, string icon, Action action)
            {
                Id = id;
                Title = title;
                Icon = icon;
                Action = action;
            }
        }
    }
}
