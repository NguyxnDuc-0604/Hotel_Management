using System.Data;
using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmKhachHang : Form
    {
        private readonly KhachHangBUS _bus = new();
        private readonly HoaDonBUS _sales = new();
        private List<HoaDonDto> _invoices = new();
        private Dictionary<int, int> _invoiceCounts = new();
        private DataTable _pointTransactions = new();

        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtSDT = null!, txtCCCD = null!, txtDiaChi = null!, txtDiem = null!, txtTrangThai = null!;
        private DataGridView dgv = null!, dgvHoaDon = null!, dgvGiaoDichDiem = null!;
        private Label lblCount = null!, lblSoHoaDon = null!;
        private Button btnKhoa = null!, btnXemCT = null!;

        public FrmKhachHang()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            DgvHelper.Format(dgvHoaDon);
            DgvHelper.Format(dgvGiaoDichDiem);
            btnKhoa.Visible = AuthSession.IsQuanLy;
            Load += (_, _) => LoadData();
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("KHÁCH HÀNG & TÍCH ĐIỂM", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã KH, họ tên, SĐT, CCCD, địa chỉ..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 KH)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "KhachHang", "DanhSach_KhachHang",
                () => ExcelImportCatalog.ForKhachHang(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaKH", HeaderText = "Mã KH", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", Width = 175 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "SĐT", Width = 110 },
                new DataGridViewTextBoxColumn { DataPropertyName = "CCCD", HeaderText = "CCCD", Width = 115 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiaChi", HeaderText = "Địa chỉ", Width = 190 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiemTichLuy", HeaderText = "Điểm", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoHoaDon", HeaderText = "Số HĐ", Width = 75, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 105 }
            );
            dgv.SelectionChanged += (_, _) => FillFormFromCurrentRow();

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 360, BackColor = Color.White, Padding = new Padding(10) };

            var pnlInput = new Panel { Dock = DockStyle.Top, Height = 135 };
            txtMa = new TextBox { Location = new Point(75, 10), Size = new Size(70, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(220, 10), Size = new Size(215, 26) };
            txtSDT = new TextBox { Location = new Point(495, 10), Size = new Size(125, 26), MaxLength = 10 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            txtCCCD = new TextBox { Location = new Point(690, 10), Size = new Size(130, 26), MaxLength = 12 };
            txtCCCD.KeyPress += AddDialogHelper.DigitsOnly;
            txtDiem = new TextBox { Location = new Point(890, 10), Size = new Size(90, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            txtDiaChi = new TextBox { Location = new Point(75, 46), Size = new Size(545, 26) };
            txtTrangThai = new TextBox { Location = new Point(710, 46), Size = new Size(140, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            var btnThem = MakeBtn("Thêm khách", Color.FromArgb(26, 188, 156), 14, 115);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 139, 105);
            btnKhoa = MakeBtn("Khóa", Color.FromArgb(230, 126, 34), 254, 105);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 369, 100);
            lblSoHoaDon = new Label { Text = "Số hóa đơn tại khách sạn: 0", Location = new Point(500, 96), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(24, 43, 73) };
            btnXemCT = MakeBtn("Xem chi tiết HĐ", Color.FromArgb(13, 110, 253), 750, 150);
            btnXemCT.Enabled = false;
            btnXemCT.Click += (_, _) =>
            {
                if (dgvHoaDon.CurrentRow?.DataBoundItem is not HoaDonDto hd) return;
                using var f = new FrmChiTietHoaDon(hd, _sales.GetChiTiet(hd.MaHD));
                f.ShowDialog(this);
            };

            btnThem.Click += (_, _) => { using var f = new FrmThemKhachHang(_bus); if (f.ShowDialog(this) == DialogResult.OK) LoadData(); };
            btnSua.Click += BtnSua_Click;
            btnKhoa.Click += BtnKhoa_Click;
            btnMoi.Click += (_, _) => ClearForm();

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã KH", Location = new Point(14, 14), AutoSize = true }, txtMa,
                new Label { Text = "Họ tên", Location = new Point(160, 14), AutoSize = true }, txtTen,
                new Label { Text = "SĐT", Location = new Point(450, 14), AutoSize = true }, txtSDT,
                new Label { Text = "CCCD", Location = new Point(635, 14), AutoSize = true }, txtCCCD,
                new Label { Text = "Điểm", Location = new Point(835, 14), AutoSize = true }, txtDiem,
                new Label { Text = "Địa chỉ", Location = new Point(14, 50), AutoSize = true }, txtDiaChi,
                new Label { Text = "Trạng thái", Location = new Point(635, 50), AutoSize = true }, txtTrangThai,
                btnThem, btnSua, btnKhoa, btnMoi, lblSoHoaDon, btnXemCT
            });

            var tabHistory = new TabControl { Dock = DockStyle.Fill };
            var tabHD = new TabPage("Lịch sử hóa đơn của khách hàng");
            dgvHoaDon = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvHoaDon.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaHD", HeaderText = "Mã HĐ", Width = 70 },
                new DataGridViewTextBoxColumn { DataPropertyName = "NgayLap", HeaderText = "Ngày lập", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNV", HeaderText = "Lễ tân", Width = 160 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TamTinh", HeaderText = "Tạm tính", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TongThanhToan", HeaderText = "Tổng thanh toán", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "PhuongThucThanhToan", HeaderText = "PT TT", Width = 110 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 105 }
            );
            dgvHoaDon.SelectionChanged += (_, _) => btnXemCT.Enabled = dgvHoaDon.CurrentRow?.DataBoundItem is HoaDonDto;
            tabHD.Controls.Add(dgvHoaDon);

            var tabDiem = new TabPage("Lịch sử giao dịch điểm");
            dgvGiaoDichDiem = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvGiaoDichDiem.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaGDDiem", HeaderText = "Mã GD", Width = 70 },
                new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Thời gian", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiGiaoDich", HeaderText = "Loại GD", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDiemThayDoi", HeaderText = "Thay đổi", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiemTruoc", HeaderText = "Trước", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiemSau", HeaderText = "Sau", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNV", HeaderText = "Nhân viên", Width = 140 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú", Width = 240 }
            );
            tabDiem.Controls.Add(dgvGiaoDichDiem);

            tabHistory.TabPages.Add(tabHD);
            tabHistory.TabPages.Add(tabDiem);

            pnlBottom.Controls.Add(tabHistory);
            pnlBottom.Controls.Add(pnlInput);

            Controls.Add(dgv);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w)
        {
            var b = new Button { Text = text, Location = new Point(x, 86), Size = new Size(w, 34), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData()
        {
            _bus.LoadData();
            _sales.LoadData();
            _invoices = _sales.GetAllHoaDon();
            _invoiceCounts = _invoices.Where(x => x.MaKH.HasValue).GroupBy(x => x.MaKH!.Value).ToDictionary(g => g.Key, g => g.Count());
            _pointTransactions = _bus.GetPointTransactions();
            ShowData(_bus.GetAll());
        }

        private void ShowData(List<KhachHangDto> list)
        {
            foreach (var kh in list) kh.SoHoaDon = _invoiceCounts.GetValueOrDefault(kh.MaKH, 0);
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} KH)";
            if (dgv.CurrentRow == null) ClearForm();
            else FillFormFromCurrentRow();
        }

        private void FillFormFromCurrentRow()
        {
            if (dgv.CurrentRow?.DataBoundItem is not KhachHangDto k) return;
            txtMa.Text = k.MaKH.ToString();
            txtTen.Text = k.HoTen;
            txtSDT.Text = k.SoDienThoai ?? "";
            txtCCCD.Text = k.CCCD ?? "";
            txtDiaChi.Text = k.DiaChi ?? "";
            txtDiem.Text = k.DiemTichLuy.ToString("N0");
            txtTrangThai.Text = k.TrangThai;

            var custInvoices = _invoices.Where(x => x.MaKH == k.MaKH).ToList();
            dgvHoaDon.DataSource = custInvoices;
            lblSoHoaDon.Text = $"Số hóa đơn tại khách sạn: {custInvoices.Count:N0}";
            btnXemCT.Enabled = dgvHoaDon.CurrentRow?.DataBoundItem is HoaDonDto;
            dgvGiaoDichDiem.DataSource = new DataView(_pointTransactions) { RowFilter = $"MaKH = {k.MaKH}" };
            btnKhoa.Text = k.TrangThai == "HOAT_DONG" ? "Khóa" : "Mở khóa";
            btnKhoa.Enabled = true;
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtTen.Clear(); txtSDT.Clear(); txtCCCD.Clear(); txtDiaChi.Clear();
            txtDiem.Text = "0"; txtTrangThai.Text = "HOAT_DONG";
            dgvHoaDon.DataSource = null;
            dgvGiaoDichDiem.DataSource = null;
            lblSoHoaDon.Text = "Số hóa đơn tại khách sạn: 0";
            btnKhoa.Enabled = false;
            btnXemCT.Enabled = false;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn khách hàng để cập nhật."); return; }
            var kh = new KhachHangDto
            {
                MaKH = int.Parse(txtMa.Text),
                HoTen = txtTen.Text,
                SoDienThoai = txtSDT.Text,
                CCCD = txtCCCD.Text,
                DiaChi = txtDiaChi.Text
            };
            string err = _bus.Update(kh);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not KhachHangDto k) return;
            string next = k.TrangThai == "HOAT_DONG" ? "KHOA" : "HOAT_DONG";
            string err = _bus.ChangeStatus(k.MaKH, k.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }
    }
}
