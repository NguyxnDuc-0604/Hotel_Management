using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Home
{
    public partial class HomeForm : Form
    {
        private readonly NhanVienDto _currentUser;

        public HomeForm(NhanVienDto currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            SetupDashboardUI();
        }

        private void SetupDashboardUI()
        {
            lblUserName.Text = $"{_currentUser.HoTen}  (@{_currentUser.TenDangNhap})";
            lblRoleBadge.Text = _currentUser.TenVaiTroHienThi.ToUpper();

            Color roleColor = _currentUser.VaiTro switch
            {
                VaiTroConstants.ADMIN => Color.FromArgb(185, 28, 28),
                VaiTroConstants.QUAN_LY => UiTheme.CharcoalDark,
                VaiTroConstants.LE_TAN => UiTheme.EmeraldPrimary,
                VaiTroConstants.NHAN_VIEN_KHO => UiTheme.GoldButton,
                _ => UiTheme.MutedText
            };

            lblRoleBadge.BackColor = roleColor;
            lblSubTitle.Text = $"Xin chào {_currentUser.HoTen} — Chọn phân hệ nghiệp vụ bên dưới để bắt đầu làm việc";

            LoadRoleTiles();
        }

        private void LoadRoleTiles()
        {
            flowTiles.Controls.Clear();
            foreach (var tile in GetTilesForRole(_currentUser.VaiTro))
            {
                flowTiles.Controls.Add(CreateTileCard(tile));
            }
        }

        private Panel CreateTileCard(DashboardTileItem tile)
        {
            Panel card = new Panel
            {
                Size = new Size(235, 165),
                Margin = new Padding(14),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = tile
            };

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = UiTheme.ChampagneGold,
                Cursor = Cursors.Hand
            };

            Label lblIcon = new Label
            {
                Text = tile.Icon,
                Font = new Font("Segoe UI Emoji", 28F),
                ForeColor = UiTheme.CharcoalDark,
                Size = new Size(233, 58),
                Location = new Point(0, 14),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            Label lblTitle = new Label
            {
                Text = tile.Title,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiTheme.CharcoalDark,
                Size = new Size(220, 34),
                Location = new Point(7, 78),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };

            Label lblDesc = new Label
            {
                Text = tile.Subtitle,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UiTheme.MutedText,
                Size = new Size(215, 38),
                Location = new Point(10, 114),
                TextAlign = ContentAlignment.TopCenter,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };

            void OnMouseEnter(object? s, EventArgs e)
            {
                card.BackColor = Color.FromArgb(248, 250, 252);
                topBar.BackColor = UiTheme.EmeraldPrimary;
                lblTitle.ForeColor = UiTheme.EmeraldPrimary;
            }

            void OnMouseLeave(object? s, EventArgs e)
            {
                card.BackColor = Color.White;
                topBar.BackColor = UiTheme.ChampagneGold;
                lblTitle.ForeColor = UiTheme.CharcoalDark;
            }

            void OnTileClick(object? s, EventArgs e) => OpenMainFormWithFeature(tile.FeatureId);

            foreach (Control c in new Control[] { card, topBar, lblIcon, lblTitle, lblDesc })
            {
                c.MouseEnter += OnMouseEnter;
                c.MouseLeave += OnMouseLeave;
                c.Click += OnTileClick;
            }

            card.Controls.AddRange(new Control[] { topBar, lblIcon, lblTitle, lblDesc });
            return card;
        }

        private void OpenMainFormWithFeature(string featureId)
        {
            this.Hide();

            MainForm mainForm = new MainForm(_currentUser, featureId);
            mainForm.WindowState = FormWindowState.Maximized;
            mainForm.FormClosed += (_, _) =>
            {
                if (mainForm.IsLoggedOut)
                {
                    this.Close();
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    this.Show();
                }
            };

            mainForm.Show();
        }

        private static List<DashboardTileItem> GetTilesForRole(string vaiTro)
        {
            var list = new List<DashboardTileItem>();

            switch (vaiTro)
            {
                case VaiTroConstants.ADMIN:
                    list.Add(new DashboardTileItem("NV", "Quản Lý Nhân Viên", "👤", "Hồ sơ, tài khoản & phân quyền"));
                    list.Add(new DashboardTileItem("PARAM", "Cấu Hình Tham Số", "⚙️", "Thuế VAT, tích điểm & tồn kho"));
                    break;

                case VaiTroConstants.QUAN_LY:
                    list.Add(new DashboardTileItem("PHONG", "Quản Lý Phòng", "🛏️", "Danh mục phòng, tầng & trạng thái"));
                    list.Add(new DashboardTileItem("LOAI_PHONG", "Quản Lý Loại Phòng", "🏨", "Bảng giá đêm/giờ & sức chứa"));
                    list.Add(new DashboardTileItem("DICH_VU", "Dịch Vụ & Minibar", "🛎️", "Bảng giá dịch vụ khách sạn"));
                    list.Add(new DashboardTileItem("VAT_TU", "Vật Tư Khách Sạn", "🧴", "Danh mục đồ tiêu hao & tồn kho"));
                    list.Add(new DashboardTileItem("NCC", "Nhà Cung Cấp", "🏢", "Đối tác cung ứng vật tư"));
                    list.Add(new DashboardTileItem("KM", "Quản Lý Khuyến Mãi", "🎁", "KM theo loại phòng & hóa đơn"));
                    list.Add(new DashboardTileItem("KH", "Khách Hàng & Điểm", "👥", "Tra cứu điểm & lịch sử lưu trú"));
                    list.Add(new DashboardTileItem("GS_NHAP", "Giám Sát Nhập Kho", "📦", "Kiểm tra & duyệt phiếu nhập"));
                    list.Add(new DashboardTileItem("GS_BAN", "Giám Sát Hóa Đơn", "🧾", "Theo dõi thanh toán toàn khách sạn"));
                    list.Add(new DashboardTileItem("THONG_KE", "Báo Cáo Thống Kê", "📊", "Doanh thu, chi phí & theo quý"));
                    break;

                case VaiTroConstants.LE_TAN:
                    list.Add(new DashboardTileItem("POS", "Trả Phòng & Hóa Đơn", "🛎️", "Tính tiền phòng, dịch vụ & in PDF"));
                    list.Add(new DashboardTileItem("DAT_PHONG", "Đặt & Nhận Phòng", "🔑", "Tạo đặt phòng, check-in & hủy"));
                    list.Add(new DashboardTileItem("TRA_CUU_PHONG", "Tra Cứu Phòng & Giá", "🔍", "Trạng thái phòng & giá khuyến mãi"));
                    list.Add(new DashboardTileItem("QL_KH", "Khách Thân Thiết", "👥", "Đăng ký thành viên & tích điểm"));
                    list.Add(new DashboardTileItem("HD_CA", "Lịch Sử Hóa Đơn", "🧾", "Các hóa đơn đã lập trong ca"));
                    break;

                case VaiTroConstants.NHAN_VIEN_KHO:
                    list.Add(new DashboardTileItem("LAP_PN", "Lập Phiếu Nhập VT", "📥", "Tạo phiếu nhập vật tư từ NCC"));
                    list.Add(new DashboardTileItem("DS_PN", "Danh Sách Phiếu Nhập", "📋", "Quản lý phiếu chờ & đã duyệt"));
                    list.Add(new DashboardTileItem("TRA_CUU_NCC", "Tra Cứu NCC", "🏭", "Thông tin đối tác cung ứng"));
                    list.Add(new DashboardTileItem("TON_KHO", "Kiểm Tra Tồn Kho", "📦", "Cảnh báo vật tư sắp hết"));
                    break;
            }

            return list;
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private class DashboardTileItem
        {
            public string FeatureId { get; }
            public string Title { get; }
            public string Icon { get; }
            public string Subtitle { get; }

            public DashboardTileItem(string featureId, string title, string icon, string subtitle)
            {
                FeatureId = featureId;
                Title = title;
                Icon = icon;
                Subtitle = subtitle;
            }
        }
    }
}
