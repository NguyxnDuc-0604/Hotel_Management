using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.LeTan
{
    public class FrmDanhSachHoaDon : Form
    {
        private readonly HoaDonBUS _bus = new();
        private readonly bool _monitoring;
        private List<HoaDonDto> _filteredList = new();

        private Label lblTitle = null!, lblCount = null!;
        private DateTimePicker dtpTuNgay = null!, dtpDenNgay = null!;
        private ComboBox cboNhanVien = null!, cboKhoangTien = null!;
        private TextBox txtSearch = null!;
        private ListView lvHD = null!, lvCT = null!;
        private Button btnHuy = null!, btnInfo = null!, btnPDF = null!;

        public FrmDanhSachHoaDon() : this(false) { }

        public FrmDanhSachHoaDon(bool monitoring)
        {
            _monitoring = monitoring;
            InitializeUI();
            DgvHelper.FormatListView(lvHD);
            DgvHelper.FormatListView(lvCT);

            lblTitle.Text = _monitoring ? "GIÁM SÁT HÓA ĐƠN KHÁCH SẠN" : "LỊCH SỬ HÓA ĐƠN";
            btnHuy.Visible = !_monitoring && AuthSession.IsLeTan;
            btnHuy.Enabled = false;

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
            lblTitle = UiTheme.CreatePageTitle("", 14, 12);
            lblCount = new Label { Text = "(0 hóa đơn)", Location = new Point(340, 16), AutoSize = true, ForeColor = UiTheme.MutedText };

            dtpTuNgay = new DateTimePicker { Location = new Point(75, 52), Size = new Size(125, 26), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            dtpDenNgay = new DateTimePicker { Location = new Point(265, 52), Size = new Size(125, 26), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            cboNhanVien = new ComboBox { Location = new Point(465, 52), Size = new Size(165, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKhoangTien = new ComboBox { Location = new Point(705, 52), Size = new Size(150, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboKhoangTien.Items.AddRange(new object[] { "Tất cả", "Dưới 1 triệu", "1 - 3 triệu", "3 - 5 triệu", "Trên 5 triệu" });
            cboKhoangTien.SelectedIndex = 0;

            var btnLoc = new Button { Text = "Lọc", Location = new Point(868, 50), Size = new Size(70, 30), BackColor = UiTheme.EmeraldPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnLoc.FlatAppearance.BorderSize = 0;
            btnLoc.Click += (_, _) => ApplyFilter();

            txtSearch = new TextBox { Location = new Point(540, 12), Size = new Size(398, 26), PlaceholderText = "Tìm mã HĐ, tên lễ tân, tên/SĐT khách hàng..." };
            txtSearch.TextChanged += (_, _) => ApplySearch();

            pnlTop.Controls.AddRange(new Control[]
            {
                lblTitle, lblCount, txtSearch,
                new Label { Text = "Từ ngày", Location = new Point(14, 56), AutoSize = true }, dtpTuNgay,
                new Label { Text = "Đến ngày", Location = new Point(206, 56), AutoSize = true }, dtpDenNgay,
                new Label { Text = "Lễ tân", Location = new Point(405, 56), AutoSize = true }, cboNhanVien,
                new Label { Text = "Mức tiền", Location = new Point(640, 56), AutoSize = true }, cboKhoangTien, btnLoc
            });

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };

            lvHD = new ListView { Dock = DockStyle.Fill };
            lvHD.Columns.Add("Mã HĐ", 65);
            lvHD.Columns.Add("Ngày lập", 130);
            lvHD.Columns.Add("Lễ tân", 150);
            lvHD.Columns.Add("Khách hàng", 160);
            lvHD.Columns.Add("SĐT", 105);
            lvHD.Columns.Add("Tạm tính", 110, HorizontalAlignment.Right);
            lvHD.Columns.Add("Cọc trừ", 100, HorizontalAlignment.Right);
            lvHD.Columns.Add("Tổng TT", 120, HorizontalAlignment.Right);
            lvHD.Columns.Add("Trạng thái", 105);
            lvHD.SelectedIndexChanged += (_, _) => ShowChiTiet();

            lvCT = new ListView { Dock = DockStyle.Fill };
            lvCT.Columns.Add("STT", 50);
            lvCT.Columns.Add("Loại", 95);
            lvCT.Columns.Add("Hạng mục (Phòng / Dịch vụ)", 310);
            lvCT.Columns.Add("SL", 60, HorizontalAlignment.Right);
            lvCT.Columns.Add("Đơn giá", 115, HorizontalAlignment.Right);
            lvCT.Columns.Add("Giảm giá", 105, HorizontalAlignment.Right);
            lvCT.Columns.Add("Thành tiền", 125, HorizontalAlignment.Right);

            split.Panel1.Controls.Add(lvHD);
            split.Panel2.Controls.Add(lvCT);

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.White, Padding = new Padding(12) };
            btnInfo = MakeBtn("Xem chi tiết", Color.FromArgb(13, 110, 253), 16, 125);
            btnPDF = MakeBtn("Xuất PDF", Color.FromArgb(220, 53, 69), 152, 115);
            btnHuy = MakeBtn("Hủy hóa đơn", Color.FromArgb(230, 126, 34), 278, 130);

            btnInfo.Enabled = false;
            btnPDF.Enabled = false;
            btnInfo.Click += (_, _) => OnXemChiTiet();
            btnPDF.Click += (_, _) => OnXuatPDF();
            btnHuy.Click += (_, _) => OnHuyHoaDon();

            pnlBot.Controls.AddRange(new Control[] { btnInfo, btnPDF, btnHuy });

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
            int? emp = cboNhanVien.SelectedItem is NhanVienItem it ? it.MaNV : null;
            int band = cboKhoangTien.SelectedIndex;

            _filteredList = _bus.GetAllHoaDon().Where(h =>
                (!emp.HasValue || h.MaNV == emp) &&
                (!from.HasValue || h.NgayLap.Date >= from.Value) &&
                (!to.HasValue || h.NgayLap.Date <= to.Value) &&
                MatchesAmount(h.TongThanhToan, band)).ToList();

            ApplySearch();
        }

        private static bool MatchesAmount(decimal total, int band) => band switch
        {
            1 => total < 1_000_000,
            2 => total >= 1_000_000 && total < 3_000_000,
            3 => total >= 3_000_000 && total < 5_000_000,
            4 => total >= 5_000_000,
            _ => true
        };

        private void ApplySearch()
        {
            string kw = txtSearch.Text.Trim();
            var list = string.IsNullOrEmpty(kw)
                ? _filteredList
                : _filteredList.Where(h =>
                    h.MaHD.ToString().Contains(kw) ||
                    h.TenNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    h.TenKhachHienThi.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    (h.SoDienThoaiKH ?? "").Contains(kw)).ToList();

            lvHD.Items.Clear();
            lvCT.Items.Clear();
            foreach (var h in list)
            {
                var lvi = new ListViewItem(h.MaHD.ToString()) { Tag = h };
                lvi.SubItems.Add(h.NgayLap.ToString("dd/MM/yyyy HH:mm"));
                lvi.SubItems.Add(h.TenNV);
                lvi.SubItems.Add(h.TenKhachHienThi);
                lvi.SubItems.Add(h.SoDienThoaiKH ?? "");
                lvi.SubItems.Add(h.TamTinh.ToString("N0"));
                lvi.SubItems.Add(h.TienCocDaTru.ToString("N0"));
                lvi.SubItems.Add(h.TongThanhToan.ToString("N0"));
                lvi.SubItems.Add(HoaDonExportHelper.TrangThaiHienThi(h.TrangThai));
                lvHD.Items.Add(lvi);
            }
            lblCount.Text = $"({list.Count} hóa đơn)";
            UpdateButtons(null);
        }

        private HoaDonDto? SelectedHD => lvHD.SelectedItems.Count > 0 ? lvHD.SelectedItems[0].Tag as HoaDonDto : null;

        private void ShowChiTiet()
        {
            lvCT.Items.Clear();
            var hd = SelectedHD;
            UpdateButtons(hd);
            if (hd == null) return;
            var cts = _bus.GetChiTiet(hd.MaHD);
            for (int i = 0; i < cts.Count; i++)
            {
                var ct = cts[i];
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(ct.LoaiMuc == "TIEN_PHONG" ? "Tiền phòng" : "Dịch vụ");
                lvi.SubItems.Add(ct.TenMuc);
                lvi.SubItems.Add(ct.SoLuong.ToString("N0"));
                lvi.SubItems.Add(ct.DonGia.ToString("N0"));
                lvi.SubItems.Add(ct.GiamGia.ToString("N0"));
                lvi.SubItems.Add(ct.ThanhTien.ToString("N0"));
                lvCT.Items.Add(lvi);
            }
        }

        private void UpdateButtons(HoaDonDto? hd)
        {
            btnInfo.Enabled = hd != null;
            btnPDF.Enabled = hd != null;
            btnHuy.Enabled = hd != null && hd.TrangThai == "HOAN_TAT" && !_monitoring && AuthSession.IsLeTan;
        }

        private void OnXemChiTiet()
        {
            var hd = SelectedHD;
            if (hd == null) return;
            using var f = new FrmChiTietHoaDon(hd, _bus.GetChiTiet(hd.MaHD));
            f.ShowDialog(this);
        }

        private void OnXuatPDF()
        {
            var hd = SelectedHD;
            if (hd == null) return;
            if (HoaDonExportHelper.ExportToPdf(hd, _bus.GetChiTiet(hd.MaHD), out string path, out string err))
                MessageBox.Show($"Đã xuất PDF thành công:\n{path}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void OnHuyHoaDon()
        {
            var hd = SelectedHD;
            if (hd == null) return;
            if (MessageBox.Show($"Xác nhận HỦY hóa đơn #{hd.MaHD}?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.HuyHoaDon(hd.MaHD);
            if (err != "") { MessageBox.Show(err, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ApplyFilter();
        }

        private record NhanVienItem(int? MaNV, string HoTen)
        {
            public override string ToString() => MaNV.HasValue ? $"{MaNV} - {HoTen}" : HoTen;
        }
    }
}
