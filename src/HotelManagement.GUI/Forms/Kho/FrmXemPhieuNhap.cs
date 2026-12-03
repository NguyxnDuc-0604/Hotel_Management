using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Kho
{
    public class FrmXemPhieuNhap : Form
    {
        private readonly PhieuNhapBUS _bus = new();
        private TextBox txtSearch = null!;
        private ComboBox cboTrangThai = null!;
        private ListView lvPN = null!, lvCT = null!;
        private Button btnHuy = null!;

        public FrmXemPhieuNhap()
        {
            InitializeUI();
            DgvHelper.FormatListView(lvPN);
            DgvHelper.FormatListView(lvCT);
            Load += (_, _) => { _bus.LoadData(); RefreshList(); };
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("DANH SÁCH PHIẾU NHẬP VẬT TƯ", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 280, Margin = new Padding(0, 0, 8, 0), PlaceholderText = "Tìm mã PN, nhà cung cấp..." };
            txtSearch.TextChanged += (_, _) => RefreshList();
            cboTrangThai = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "CHO_XAC_NHAN", "DA_XAC_NHAN", "DA_HUY" });
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += (_, _) => RefreshList();
            pnlTools.Controls.AddRange(new Control[] { txtSearch, cboTrangThai });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 270 };
            lvPN = new ListView { Dock = DockStyle.Fill };
            lvPN.Columns.Add("Mã PN", 65);
            lvPN.Columns.Add("Ngày nhập", 135);
            lvPN.Columns.Add("Nhà cung cấp", 250);
            lvPN.Columns.Add("NV lập", 150);
            lvPN.Columns.Add("Tổng tiền", 125, HorizontalAlignment.Right);
            lvPN.Columns.Add("Trạng thái", 125);
            lvPN.Columns.Add("Ghi chú", 220);
            lvPN.SelectedIndexChanged += (_, _) => ShowChiTiet();

            lvCT = new ListView { Dock = DockStyle.Fill };
            lvCT.Columns.Add("STT", 55);
            lvCT.Columns.Add("Mã VT", 75);
            lvCT.Columns.Add("Tên vật tư", 320);
            lvCT.Columns.Add("ĐVT", 90);
            lvCT.Columns.Add("SL", 90, HorizontalAlignment.Right);
            lvCT.Columns.Add("Đơn giá", 125, HorizontalAlignment.Right);
            lvCT.Columns.Add("Thành tiền", 140, HorizontalAlignment.Right);
            split.Panel1.Controls.Add(lvPN);
            split.Panel2.Controls.Add(lvCT);

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.White, Padding = new Padding(12) };
            btnHuy = new Button { Text = "Hủy phiếu chờ duyệt", Location = new Point(16, 10), Size = new Size(165, 34), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (_, _) =>
            {
                if (lvPN.SelectedItems.Count == 0 || lvPN.SelectedItems[0].Tag is not PhieuNhapDto pn) return;
                if (MessageBox.Show($"Hủy phiếu nhập #{pn.MaPN}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                string err = _bus.HuyPhieu(pn.MaPN);
                if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                RefreshList();
            };
            pnlBot.Controls.Add(btnHuy);

            Controls.Add(split);
            Controls.Add(pnlBot);
            Controls.Add(pnlTop);
        }

        private void RefreshList()
        {
            string kw = txtSearch.Text.Trim();
            string? tt = cboTrangThai.SelectedIndex > 0 ? cboTrangThai.Text : null;
            var list = _bus.GetAllPhieu().Where(p =>
                (tt == null || p.TrangThai == tt) &&
                (string.IsNullOrEmpty(kw) || p.MaPN.ToString().Contains(kw) || p.TenNCC.Contains(kw, StringComparison.OrdinalIgnoreCase))).ToList();

            lvPN.Items.Clear();
            lvCT.Items.Clear();
            foreach (var p in list)
            {
                var lvi = new ListViewItem(p.MaPN.ToString()) { Tag = p };
                lvi.SubItems.Add(p.NgayNhap.ToString("dd/MM/yyyy HH:mm"));
                lvi.SubItems.Add(p.TenNCC);
                lvi.SubItems.Add(p.TenNV);
                lvi.SubItems.Add(p.TongTien.ToString("N0"));
                lvi.SubItems.Add(p.TrangThai);
                lvi.SubItems.Add(p.GhiChu ?? "");
                lvPN.Items.Add(lvi);
            }
            btnHuy.Enabled = false;
        }

        private void ShowChiTiet()
        {
            lvCT.Items.Clear();
            var pn = lvPN.SelectedItems.Count > 0 ? lvPN.SelectedItems[0].Tag as PhieuNhapDto : null;
            btnHuy.Enabled = pn != null && pn.TrangThai == "CHO_XAC_NHAN";
            if (pn == null) return;
            var cts = _bus.GetChiTiet(pn.MaPN);
            for (int i = 0; i < cts.Count; i++)
            {
                var ct = cts[i];
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(ct.MaVT.ToString());
                lvi.SubItems.Add(ct.TenVT);
                lvi.SubItems.Add(ct.DonViTinh);
                lvi.SubItems.Add(ct.SoLuong.ToString("N0"));
                lvi.SubItems.Add(ct.DonGiaNhap.ToString("N0"));
                lvi.SubItems.Add(ct.ThanhTien.ToString("N0"));
                lvCT.Items.Add(lvi);
            }
        }
    }
}
