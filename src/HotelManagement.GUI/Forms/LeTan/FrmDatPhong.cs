using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.LeTan
{
    public class FrmDatPhong : Form
    {
        private readonly DatPhongBUS _bus = new();
        private readonly KhachHangBUS _khBus = new();
        private TextBox txtSearch = null!, txtMaKH = null!, txtTenKH = null!, txtMaPhong = null!, txtTenPhong = null!, txtGhiChu = null!;
        private ComboBox cboFilterTT = null!;
        private DateTimePicker dtNhan = null!, dtTra = null!;
        private NumericUpDown numSoNguoi = null!, numTienCoc = null!;
        private CheckBox chkNhanNgay = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnCheckIn = null!, btnHuyDP = null!;

        public FrmDatPhong()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            Load += (_, _) => LoadData();
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ ĐẶT PHÒNG & NHẬN PHÒNG (CHECK-IN)", 14, 16);

            var pnlTools = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };
            txtSearch = new TextBox { Width = 250, Margin = new Padding(0, 0, 8, 0), PlaceholderText = "Mã ĐP, phòng, tên/SĐT khách..." };
            txtSearch.TextChanged += (_, _) => ApplyFilter();

            cboFilterTT = new ComboBox { Width = 145, Margin = new Padding(0, 0, 10, 0), DropDownStyle = ComboBoxStyle.DropDownList };
            cboFilterTT.Items.AddRange(new object[] { "TAT_CA", "DA_DAT", "DANG_O", "DA_TRA_PHONG", "DA_HUY" });
            cboFilterTT.SelectedIndex = 0;
            cboFilterTT.SelectedIndexChanged += (_, _) => ApplyFilter();

            lblCount = new Label { Text = "(0 phiếu)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, cboFilterTT, lblCount });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaDP", HeaderText = "Mã ĐP", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoPhong", HeaderText = "Phòng", Width = 75 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenLoaiPhong", HeaderText = "Loại phòng", Width = 140 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenKH", HeaderText = "Khách hàng", Width = 155 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoaiKH", HeaderText = "SĐT", Width = 105 },
                new DataGridViewTextBoxColumn { DataPropertyName = "NgayNhanPhongDuKien", HeaderText = "Nhận DK", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NgayTraPhongDuKien", HeaderText = "Trả DK", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TienCoc", HeaderText = "Tiền cọc", Width = 105, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 115 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                bool isDaDat = dgv.CurrentRow?.DataBoundItem is DatPhongDto dp && dp.TrangThai == "DA_DAT";
                btnCheckIn.Enabled = isDaDat;
                btnHuyDP.Enabled = isDaDat;
            };

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 198, BackColor = Color.White, Padding = new Padding(12) };
            txtMaKH = new TextBox { Location = new Point(105, 14), Size = new Size(65, 26) };
            txtMaKH.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaKH.Leave += (_, _) => { if (int.TryParse(txtMaKH.Text, out int id)) txtTenKH.Text = _bus.TimKhachHang(id)?.HoTen ?? "(Không thấy)"; else txtTenKH.Clear(); };
            var btnPickKH = new Button { Text = "...", Location = new Point(174, 13), Size = new Size(34, 27), Cursor = Cursors.Hand };
            btnPickKH.Click += (_, _) => PickKH();
            txtTenKH = new TextBox { Location = new Point(214, 14), Size = new Size(200, 26), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), TabStop = false };
            var btnThemKH = new Button { Text = "+ Khách", Location = new Point(420, 13), Size = new Size(78, 27), BackColor = UiTheme.EmeraldPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnThemKH.FlatAppearance.BorderSize = 0;
            btnThemKH.Click += (_, _) => { _khBus.LoadData(); using var f = new FrmThemKhachHang(_khBus); if (f.ShowDialog(this) == DialogResult.OK && f.AddedCustomer != null) { _bus.LoadData(); txtMaKH.Text = f.AddedCustomer.MaKH.ToString(); txtTenKH.Text = f.AddedCustomer.HoTen; } };

            txtMaPhong = new TextBox { Location = new Point(595, 14), Size = new Size(65, 26) };
            txtMaPhong.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaPhong.Leave += (_, _) => { if (int.TryParse(txtMaPhong.Text, out int id)) txtTenPhong.Text = _bus.TimPhong(id)?.TenHienThi ?? "(Không thấy)"; else txtTenPhong.Clear(); };
            var btnPickP = new Button { Text = "...", Location = new Point(664, 13), Size = new Size(34, 27), Cursor = Cursors.Hand };
            btnPickP.Click += (_, _) => PickPhong();
            txtTenPhong = new TextBox { Location = new Point(704, 14), Size = new Size(240, 26), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), TabStop = false };

            dtNhan = new DateTimePicker { Location = new Point(105, 54), Size = new Size(165, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Value = DateTime.Now };
            dtTra = new DateTimePicker { Location = new Point(350, 54), Size = new Size(165, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Value = DateTime.Now.AddDays(1) };
            numSoNguoi = new NumericUpDown { Location = new Point(605, 54), Size = new Size(70, 26), Minimum = 1, Maximum = 10, Value = 2 };
            numTienCoc = new NumericUpDown { Location = new Point(765, 54), Size = new Size(140, 26), Maximum = 100_000_000, Increment = 100_000, ThousandsSeparator = true };

            txtGhiChu = new TextBox { Location = new Point(105, 94), Size = new Size(570, 26) };
            chkNhanNgay = new CheckBox { Text = "Nhận phòng ngay (Check-in)", Location = new Point(700, 96), AutoSize = true };

            var btnTao = MakeBtn("Tạo đặt phòng", UiTheme.EmeraldPrimary, 16, 145);
            btnCheckIn = MakeBtn("Nhận phòng (Check-in)", UiTheme.GoldButton, 175, 175);
            btnHuyDP = MakeBtn("Hủy đặt phòng", Color.FromArgb(185, 28, 28), 364, 140);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(100, 116, 139), 518, 105);

            btnCheckIn.Enabled = false;
            btnHuyDP.Enabled = false;
            btnTao.Click += (_, _) => OnCreateBooking();
            btnCheckIn.Click += (_, _) => OnCheckIn();
            btnHuyDP.Click += (_, _) => OnCancelBooking();
            btnMoi.Click += (_, _) => { LoadData(); ClearInput(); };

            pnlBottom.Controls.AddRange(new Control[]
            {
                new Label { Text = "Khách hàng", Location = new Point(16, 18), AutoSize = true }, txtMaKH, btnPickKH, txtTenKH, btnThemKH,
                new Label { Text = "Phòng trống", Location = new Point(510, 18), AutoSize = true }, txtMaPhong, btnPickP, txtTenPhong,
                new Label { Text = "Nhận phòng", Location = new Point(16, 58), AutoSize = true }, dtNhan,
                new Label { Text = "Trả phòng", Location = new Point(280, 58), AutoSize = true }, dtTra,
                new Label { Text = "Số người", Location = new Point(530, 58), AutoSize = true }, numSoNguoi,
                new Label { Text = "Tiền cọc", Location = new Point(695, 58), AutoSize = true }, numTienCoc,
                new Label { Text = "Ghi chú", Location = new Point(16, 98), AutoSize = true }, txtGhiChu, chkNhanNgay,
                btnTao, btnCheckIn, btnHuyDP, btnMoi
            });

            Controls.Add(dgv);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w)
        {
            var b = new Button { Text = text, Location = new Point(x, 142), Size = new Size(w, 36), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData() { _bus.LoadData(); ApplyFilter(); }

        private void ApplyFilter()
        {
            string kw = txtSearch.Text.Trim().ToLower();
            string tt = cboFilterTT.SelectedItem?.ToString() ?? "TAT_CA";
            var list = _bus.GetAll().Where(x =>
                (tt == "TAT_CA" || x.TrangThai == tt) &&
                (string.IsNullOrEmpty(kw) || x.MaDP.ToString().Contains(kw) || x.SoPhong.ToLower().Contains(kw) ||
                 x.TenKH.ToLower().Contains(kw) || (x.SoDienThoaiKH ?? "").Contains(kw))).ToList();
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} phiếu)";
        }

        private void ClearInput()
        {
            txtMaKH.Clear(); txtTenKH.Clear(); txtMaPhong.Clear(); txtTenPhong.Clear(); txtGhiChu.Clear();
            numSoNguoi.Value = 2; numTienCoc.Value = 0; chkNhanNgay.Checked = false;
            dtNhan.Value = DateTime.Now; dtTra.Value = DateTime.Now.AddDays(1);
        }

        private void PickKH()
        {
            ChonDuLieu.Ma = null;
            using var f = new FrmChon("Chọn khách hàng", kw => _bus.SearchKhachHang(kw),
                new (string, string, string?)[] { ("Mã KH", "MaKH", null), ("Họ tên", "HoTen", null), ("SĐT", "SoDienThoai", null), ("CCCD", "CCCD", null) }, "MaKH");
            if (f.ShowDialog(this) == DialogResult.OK && ChonDuLieu.Ma.HasValue)
            {
                var kh = _bus.TimKhachHang(ChonDuLieu.Ma.Value);
                if (kh != null) { txtMaKH.Text = kh.MaKH.ToString(); txtTenKH.Text = kh.HoTen; }
            }
        }

        private void PickPhong()
        {
            ChonDuLieu.Ma = null;
            using var f = new FrmChon("Chọn phòng trống", kw => _bus.SearchPhongTrong(kw),
                new (string, string, string?)[] { ("Mã", "MaPhong", null), ("Số phòng", "SoPhong", null), ("Tầng", "Tang", null), ("Loại", "TenLoaiPhong", null), ("Giá đêm", "GiaTheoDem", "N0"), ("Tối đa", "SoNguoiToiDa", null) }, "MaPhong");
            if (f.ShowDialog(this) == DialogResult.OK && ChonDuLieu.Ma.HasValue)
            {
                var p = _bus.TimPhong(ChonDuLieu.Ma.Value);
                if (p != null) { txtMaPhong.Text = p.MaPhong.ToString(); txtTenPhong.Text = p.TenHienThi; }
            }
        }

        private void OnCreateBooking()
        {
            var dp = new DatPhongDto
            {
                MaKH = int.TryParse(txtMaKH.Text, out int kh) ? kh : 0,
                MaPhong = int.TryParse(txtMaPhong.Text, out int ph) ? ph : 0,
                NgayNhanPhongDuKien = dtNhan.Value,
                NgayTraPhongDuKien = dtTra.Value,
                SoNguoi = (int)numSoNguoi.Value,
                TienCoc = numTienCoc.Value,
                GhiChu = txtGhiChu.Text
            };
            string err = _bus.CreateBooking(dp, chkNhanNgay.Checked);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show(chkNhanNgay.Checked ? "Đã tạo phiếu và nhận phòng thành công!" : "Đã tạo phiếu đặt phòng thành công!");
            LoadData();
            ClearInput();
        }

        private void OnCheckIn()
        {
            if (dgv.CurrentRow?.DataBoundItem is not DatPhongDto dp) return;
            if (MessageBox.Show($"Xác nhận khách {dp.TenKH} nhận phòng {dp.SoPhong}?", "Check-in", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.CheckIn(dp.MaDP);
            if (err != "") { MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            LoadData();
        }

        private void OnCancelBooking()
        {
            if (dgv.CurrentRow?.DataBoundItem is not DatPhongDto dp) return;
            if (MessageBox.Show($"Hủy phiếu đặt phòng #{dp.MaDP} (Phòng {dp.SoPhong})?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.CancelBooking(dp.MaDP);
            if (err != "") { MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            LoadData();
        }
    }
}
