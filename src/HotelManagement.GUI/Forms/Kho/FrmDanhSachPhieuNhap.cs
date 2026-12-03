using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Kho
{
    public class FrmDanhSachPhieuNhap : Form
    {
        private readonly PhieuNhapBUS _bus = new();
        private List<PhieuNhapDto> _filteredList = new();

        private ComboBox cboTrangThai = null!, cboNhanVien = null!, cboKhoangTien = null!;
        private DateTimePicker dtpTuNgay = null!, dtpDenNgay = null!;
        private TextBox txtSearch = null!;
        private ListView lvPN = null!, lvCT = null!;
        private Label lblCount = null!;
        private Button btnDuyet = null!, btnHuy = null!;

        public FrmDanhSachPhieuNhap()
        {
            InitializeUI();
            DgvHelper.FormatListView(lvPN);
            DgvHelper.FormatListView(lvCT);
            Load += (_, _) =>
            {
                _bus.LoadData();
                PopulateEmployees();
                ApplyFilter();
            };
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Color.White };
            var lblTitle = UiTheme.CreatePageTitle("GIÁM SÁT & DUYỆT PHIẾU NHẬP VẬT TƯ", 14, 12);
            lblCount = new Label { Text = "(0 phiếu)", Location = new Point(420, 16), AutoSize = true, ForeColor = UiTheme.MutedText };
            txtSearch = new TextBox { Location = new Point(545, 12), Size = new Size(405, 26), PlaceholderText = "Tìm mã phiếu, mã NCC, tên NCC..." };
            txtSearch.TextChanged += (_, _) => ApplySearch();

            dtpTuNgay = new DateTimePicker { Location = new Point(70, 52), Size = new Size(120, 26), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            dtpDenNgay = new DateTimePicker { Location = new Point(255, 52), Size = new Size(120, 26), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            cboTrangThai = new ComboBox { Location = new Point(450, 52), Size = new Size(140, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "CHO_XAC_NHAN", "DA_XAC_NHAN", "DA_HUY" });
            cboTrangThai.SelectedIndex = 0;

            cboNhanVien = new ComboBox { Location = new Point(655, 52), Size = new Size(150, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKhoangTien = new ComboBox { Location = new Point(820, 52), Size = new Size(120, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKhoangTien.Items.AddRange(new object[] { "Tất cả", "< 1 triệu", "1 - 5 triệu", ">= 5 triệu" });
            cboKhoangTien.SelectedIndex = 0;

            var btnLoc = new Button { Text = "Lọc", Location = new Point(950, 50), Size = new Size(65, 30), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLoc.FlatAppearance.BorderSize = 0;
            btnLoc.Click += (_, _) => ApplyFilter();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblTitle, lblCount, txtSearch,
                new Label { Text = "Từ ngày", Location = new Point(14, 56), AutoSize = true }, dtpTuNgay,
                new Label { Text = "Đến ngày", Location = new Point(198, 56), AutoSize = true }, dtpDenNgay,
                new Label { Text = "Trạng thái", Location = new Point(385, 56), AutoSize = true }, cboTrangThai,
                new Label { Text = "NV lập", Location = new Point(602, 56), AutoSize = true }, cboNhanVien, cboKhoangTien, btnLoc
            });

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };
            lvPN = new ListView { Dock = DockStyle.Fill };
            lvPN.Columns.Add("Mã PN", 65);
            lvPN.Columns.Add("Ngày nhập", 130);
            lvPN.Columns.Add("Nhà cung cấp", 230);
            lvPN.Columns.Add("NV lập", 140);
            lvPN.Columns.Add("NV duyệt", 140);
            lvPN.Columns.Add("Tổng tiền", 120, HorizontalAlignment.Right);
            lvPN.Columns.Add("Trạng thái", 120);
            lvPN.SelectedIndexChanged += (_, _) => ShowChiTiet();

            lvCT = new ListView { Dock = DockStyle.Fill };
            lvCT.Columns.Add("STT", 55);
            lvCT.Columns.Add("Mã VT", 75);
            lvCT.Columns.Add("Tên vật tư", 320);
            lvCT.Columns.Add("ĐVT", 90);
            lvCT.Columns.Add("SL", 90, HorizontalAlignment.Right);
            lvCT.Columns.Add("Đơn giá nhập", 130, HorizontalAlignment.Right);
            lvCT.Columns.Add("Thành tiền", 140, HorizontalAlignment.Right);

            split.Panel1.Controls.Add(lvPN);
            split.Panel2.Controls.Add(lvCT);

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.White, Padding = new Padding(12) };
            btnDuyet = MakeBtn("Duyệt nhập kho", Color.FromArgb(16, 124, 65), 16, 155);
            btnHuy = MakeBtn("Hủy phiếu", Color.FromArgb(220, 53, 69), 182, 120);
            btnDuyet.Enabled = false;
            btnHuy.Enabled = false;
            btnDuyet.Click += (_, _) => OnDuyet();
            btnHuy.Click += (_, _) => OnHuy();
            pnlBot.Controls.AddRange(new Control[] { btnDuyet, btnHuy });

            Controls.Add(split);
            Controls.Add(pnlBot);
            Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w)
        {
            var b = new Button { Text = text, Location = new Point(x, 10), Size = new Size(w, 34), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void PopulateEmployees()
        {
            cboNhanVien.Items.Clear();
            cboNhanVien.Items.Add(new NhanVienItem(null, "Tất cả"));
            foreach (var nv in _bus.GetEmployeesForMonitoring())
                cboNhanVien.Items.Add(new NhanVienItem(nv.MaNV, nv.HoTen));
            cboNhanVien.SelectedIndex = 0;
        }

        private void ApplyFilter()
        {
            if (dtpTuNgay.Checked && dtpDenNgay.Checked && dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
                return;
            }
            DateTime? from = dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null;
            DateTime? to = dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null;
            string? tt = cboTrangThai.SelectedIndex > 0 ? cboTrangThai.Text : null;
            int? emp = cboNhanVien.SelectedItem is NhanVienItem it ? it.MaNV : null;
            int band = cboKhoangTien.SelectedIndex;

            _filteredList = _bus.GetAllPhieu().Where(p =>
                (tt == null || p.TrangThai == tt) &&
                (!emp.HasValue || p.MaNV == emp) &&
                (!from.HasValue || p.NgayNhap.Date >= from.Value) &&
                (!to.HasValue || p.NgayNhap.Date <= to.Value) &&
                (band == 0 || (band == 1 && p.TongTien < 1_000_000) || (band == 2 && p.TongTien >= 1_000_000 && p.TongTien < 5_000_000) || (band == 3 && p.TongTien >= 5_000_000))).ToList();
            ApplySearch();
        }

        private void ApplySearch()
        {
            string kw = txtSearch.Text.Trim();
            var list = string.IsNullOrEmpty(kw) ? _filteredList : _filteredList.Where(p =>
                p.MaPN.ToString().Contains(kw) || p.MaNCC.ToString().Contains(kw) ||
                p.TenNCC.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            lvPN.Items.Clear();
            lvCT.Items.Clear();
            foreach (var p in list)
            {
                var lvi = new ListViewItem(p.MaPN.ToString()) { Tag = p };
                lvi.SubItems.Add(p.NgayNhap.ToString("dd/MM/yyyy HH:mm"));
                lvi.SubItems.Add(p.TenNCC);
                lvi.SubItems.Add(p.TenNV);
                lvi.SubItems.Add(p.TenNVXacNhan ?? "");
                lvi.SubItems.Add(p.TongTien.ToString("N0"));
                lvi.SubItems.Add(p.TrangThai);
                lvPN.Items.Add(lvi);
            }
            lblCount.Text = $"({list.Count} phiếu)";
            btnDuyet.Enabled = false;
            btnHuy.Enabled = false;
        }

        private PhieuNhapDto? SelectedPN => lvPN.SelectedItems.Count > 0 ? lvPN.SelectedItems[0].Tag as PhieuNhapDto : null;

        private void ShowChiTiet()
        {
            lvCT.Items.Clear();
            var pn = SelectedPN;
            bool choDuyet = pn != null && pn.TrangThai == "CHO_XAC_NHAN";
            btnDuyet.Enabled = choDuyet && AuthSession.IsQuanLy;
            btnHuy.Enabled = choDuyet;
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

        private void OnDuyet()
        {
            var pn = SelectedPN;
            if (pn == null) return;
            if (MessageBox.Show($"Duyệt phiếu nhập #{pn.MaPN} và cộng tồn kho vật tư?", "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.DuyetPhieu(pn.MaPN);
            if (err != "") { MessageBox.Show(err, "Không thể duyệt", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Đã duyệt phiếu nhập và cập nhật tồn kho vật tư.");
            ApplyFilter();
        }

        private void OnHuy()
        {
            var pn = SelectedPN;
            if (pn == null) return;
            if (MessageBox.Show($"Hủy phiếu nhập #{pn.MaPN}?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.HuyPhieu(pn.MaPN);
            if (err != "") { MessageBox.Show(err, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ApplyFilter();
        }

        private record NhanVienItem(int? MaNV, string HoTen)
        {
            public override string ToString() => MaNV.HasValue ? $"{MaNV} - {HoTen}" : HoTen;
        }
    }
}
