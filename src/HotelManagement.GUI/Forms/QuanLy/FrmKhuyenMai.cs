using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmKhuyenMai : Form
    {
        private readonly CTKhuyenMaiBUS _bus = new();
        private bool _fill;
        private List<KMTheoLoaiPhongDto> _lpList = new();
        private List<KMTheoHoaDonDto> _hdList = new();
        private LoaiPhongDto? _lpChon;

        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtMoTa = null!, txtTrangThai = null!;
        private ComboBox cboFilterLoai = null!, cboFilterTrangThai = null!, cboLoai = null!;
        private DateTimePicker dtBatDau = null!, dtKetThuc = null!;
        private DataGridView dgv = null!;
        private ListView lv = null!;
        private Panel pnlLP = null!, pnlHD = null!;
        private GroupBox grpDetail = null!;
        private TextBox txtMaLP = null!, txtTenLP = null!;
        private NumericUpDown numPT = null!, numMucHD = null!, numSoTienGiam = null!;
        private Label lblCount = null!;

        public FrmKhuyenMai()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            DgvHelper.FormatListView(lv);
            Load += (_, _) =>
            {
                _bus.LoadData();
                ShowData(_bus.GetAll());
                ClearForm();
            };
        }

        private bool LaLoaiPhong => (cboLoai.SelectedItem?.ToString() ?? "LOAI_PHONG") == "LOAI_PHONG";

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ KHUYẾN MÃI", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 230, Margin = new Padding(0, 0, 8, 0), PlaceholderText = "Tìm mã, tên khuyến mãi..." };
            txtSearch.TextChanged += (_, _) => RefreshGrid();

            cboFilterLoai = new ComboBox { Width = 135, Margin = new Padding(0, 0, 8, 0), DropDownStyle = ComboBoxStyle.DropDownList };
            cboFilterLoai.Items.AddRange(new object[] { "TAT_CA", "LOAI_PHONG", "HOA_DON" });
            cboFilterLoai.SelectedIndex = 0;
            cboFilterLoai.SelectedIndexChanged += (_, _) => RefreshGrid();

            cboFilterTrangThai = new ComboBox { Width = 150, Margin = new Padding(0, 0, 10, 0), DropDownStyle = ComboBoxStyle.DropDownList };
            cboFilterTrangThai.Items.AddRange(new object[] { "TAT_CA", "DANG_HIEU_LUC", "CHUA_BAT_DAU", "DA_KET_THUC", "DA_HUY" });
            cboFilterTrangThai.SelectedIndex = 0;
            cboFilterTrangThai.SelectedIndexChanged += (_, _) => RefreshGrid();

            lblCount = new Label { Text = "(0 CTKM)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, cboFilterLoai, cboFilterTrangThai, lblCount });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaCTKM", HeaderText = "Mã", Width = 55 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenCTKM", HeaderText = "Tên chương trình", Width = 240 },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiKhuyenMai", HeaderText = "Loại KM", Width = 115 },
                new DataGridViewTextBoxColumn { DataPropertyName = "NgayBatDau", HeaderText = "Bắt đầu", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "NgayKetThuc", HeaderText = "Kết thúc", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThaiHienThi", HeaderText = "Trạng thái", Width = 130 },
                new DataGridViewTextBoxColumn { DataPropertyName = "MoTa", HeaderText = "Mô tả", Width = 220 }
            );
            dgv.SelectionChanged += Dgv_SelectionChanged;

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 330, BackColor = Color.White, Padding = new Padding(10) };

            var pnlForm = new Panel { Dock = DockStyle.Top, Height = 125 };
            txtMa = new TextBox { Location = new Point(75, 10), Size = new Size(70, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(225, 10), Size = new Size(270, 26) };
            cboLoai = new ComboBox { Location = new Point(575, 10), Size = new Size(135, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoai.Items.AddRange(new object[] { "LOAI_PHONG", "HOA_DON" });
            cboLoai.SelectedIndex = 0;
            cboLoai.SelectedIndexChanged += (_, _) =>
            {
                if (_fill) return;
                _lpList = new();
                _hdList = new();
                UpdateLoaiUI();
            };
            txtTrangThai = new TextBox { Location = new Point(805, 10), Size = new Size(155, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            dtBatDau = new DateTimePicker { Location = new Point(75, 46), Size = new Size(170, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
            dtKetThuc = new DateTimePicker { Location = new Point(325, 46), Size = new Size(170, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
            txtMoTa = new TextBox { Location = new Point(575, 46), Size = new Size(385, 26) };

            var btnThem = MakeBtn("Thêm CTKM", Color.FromArgb(26, 188, 156), 14, 84, 115);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 139, 84, 100);
            var btnHuyCT = MakeBtn("Hủy CTKM", Color.FromArgb(230, 126, 34), 249, 84, 105);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 364, 84, 85);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 459, 84, 95);

            btnThem.Click += (_, _) => OnAdd();
            btnSua.Click += (_, _) => OnUpdate();
            btnHuyCT.Click += (_, _) => OnCancel();
            btnXoa.Click += (_, _) => OnDelete();
            btnMoi.Click += (_, _) => ClearForm();

            pnlForm.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã KM", Location = new Point(14, 14), AutoSize = true }, txtMa,
                new Label { Text = "Tên CTKM", Location = new Point(155, 14), AutoSize = true }, txtTen,
                new Label { Text = "Loại KM", Location = new Point(510, 14), AutoSize = true }, cboLoai,
                new Label { Text = "Trạng thái", Location = new Point(725, 14), AutoSize = true }, txtTrangThai,
                new Label { Text = "Bắt đầu", Location = new Point(14, 50), AutoSize = true }, dtBatDau,
                new Label { Text = "Kết thúc", Location = new Point(255, 50), AutoSize = true }, dtKetThuc,
                new Label { Text = "Mô tả", Location = new Point(510, 50), AutoSize = true }, txtMoTa,
                btnThem, btnSua, btnHuyCT, btnXoa, btnMoi
            });

            grpDetail = new GroupBox { Dock = DockStyle.Fill, Text = "Chi tiết khuyến mãi", Padding = new Padding(8) };

            var pnlDetailTop = new Panel { Dock = DockStyle.Top, Height = 42 };
            pnlLP = new Panel { Location = new Point(0, 4), Size = new Size(720, 34) };
            txtMaLP = new TextBox { Location = new Point(65, 4), Size = new Size(55, 25) };
            txtMaLP.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaLP.Leave += (_, _) => TimLP();
            var btnPickLP = new Button { Text = "...", Location = new Point(124, 3), Size = new Size(34, 27), Cursor = Cursors.Hand };
            btnPickLP.Click += (_, _) => PickLP();
            txtTenLP = new TextBox { Location = new Point(164, 4), Size = new Size(210, 25), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            numPT = new NumericUpDown { Location = new Point(455, 4), Size = new Size(80, 25), DecimalPlaces = 2, Maximum = 100, Value = 10 };
            var btnThemLP = MakeBtn("Thêm dòng", Color.FromArgb(26, 188, 156), 548, 2, 100, 29);
            btnThemLP.Click += (_, _) => OnThemLP();
            pnlLP.Controls.AddRange(new Control[]
            {
                new Label { Text = "Loại phòng", Location = new Point(2, 8), AutoSize = true }, txtMaLP, btnPickLP, txtTenLP,
                new Label { Text = "% giảm", Location = new Point(385, 8), AutoSize = true }, numPT, btnThemLP
            });

            pnlHD = new Panel { Location = new Point(0, 4), Size = new Size(720, 34), Visible = false };
            numMucHD = new NumericUpDown { Location = new Point(115, 4), Size = new Size(150, 25), Maximum = 1_000_000_000, Increment = 100_000, ThousandsSeparator = true };
            numSoTienGiam = new NumericUpDown { Location = new Point(370, 4), Size = new Size(150, 25), Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
            var btnThemHD = MakeBtn("Thêm mức", Color.FromArgb(26, 188, 156), 535, 2, 100, 29);
            btnThemHD.Click += (_, _) => OnThemMucHD();
            pnlHD.Controls.AddRange(new Control[]
            {
                new Label { Text = "Hóa đơn từ (đ)", Location = new Point(2, 8), AutoSize = true }, numMucHD,
                new Label { Text = "Giảm tiền (đ)", Location = new Point(278, 8), AutoSize = true }, numSoTienGiam, btnThemHD
            });

            var btnXoaDong = MakeBtn("Xóa dòng chi tiết", Color.FromArgb(231, 76, 60), 740, 6, 140, 29);
            btnXoaDong.Click += (_, _) => OnXoaDong();
            pnlDetailTop.Controls.AddRange(new Control[] { pnlLP, pnlHD, btnXoaDong });

            lv = new ListView { Dock = DockStyle.Fill };
            grpDetail.Controls.Add(lv);
            grpDetail.Controls.Add(pnlDetailTop);

            pnlBottom.Controls.Add(grpDetail);
            pnlBottom.Controls.Add(pnlForm);

            Controls.Add(dgv);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int y, int w, int h = 34)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void ShowData(List<CTKhuyenMaiDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} CTKM)";
        }

        private void RefreshGrid() =>
            ShowData(_bus.Search(txtSearch.Text, cboFilterLoai.SelectedItem?.ToString(), cboFilterTrangThai.SelectedItem?.ToString()));

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not CTKhuyenMaiDto km) return;
            _fill = true;
            txtMa.Text = km.MaCTKM.ToString();
            txtTen.Text = km.TenCTKM;
            cboLoai.SelectedItem = km.LoaiKhuyenMai;
            dtBatDau.Value = km.NgayBatDau;
            dtKetThuc.Value = km.NgayKetThuc;
            txtMoTa.Text = km.MoTa ?? "";
            txtTrangThai.Text = km.TrangThaiHienThi;
            _lpList = _bus.GetChiTietLoaiPhong(km.MaCTKM).ToList();
            _hdList = _bus.GetChiTietHoaDon(km.MaCTKM).ToList();
            _fill = false;
            UpdateLoaiUI();
        }

        private void ClearForm()
        {
            _fill = true;
            txtMa.Clear(); txtTen.Clear(); txtMoTa.Clear();
            cboLoai.SelectedIndex = 0;
            dtBatDau.Value = DateTime.Now;
            dtKetThuc.Value = DateTime.Now.AddDays(30);
            txtTrangThai.Text = "CHUA_LUU";
            _lpList = new();
            _hdList = new();
            _lpChon = null;
            txtMaLP.Clear(); txtTenLP.Clear();
            _fill = false;
            UpdateLoaiUI();
            dgv.ClearSelection();
        }

        private void UpdateLoaiUI()
        {
            bool lp = LaLoaiPhong;
            pnlLP.Visible = lp;
            pnlHD.Visible = !lp;
            grpDetail.Text = lp
                ? "Chi tiết: loại phòng và % giảm giá"
                : "Chi tiết: mức hóa đơn tối thiểu và số tiền giảm";

            lv.Columns.Clear();
            lv.Columns.Add("STT", 50);
            if (lp)
            {
                lv.Columns.Add("Mã LP", 75);
                lv.Columns.Add("Tên loại phòng", 260);
                lv.Columns.Add("% giảm", 90, HorizontalAlignment.Right);
                lv.Columns.Add("Giá gốc / đêm", 130, HorizontalAlignment.Right);
                lv.Columns.Add("Giá sau giảm", 130, HorizontalAlignment.Right);
            }
            else
            {
                lv.Columns.Add("Hóa đơn từ (đ)", 220, HorizontalAlignment.Right);
                lv.Columns.Add("Số tiền giảm (đ)", 220, HorizontalAlignment.Right);
            }
            RefreshDetail();
        }

        private void RefreshDetail()
        {
            lv.Items.Clear();
            if (LaLoaiPhong)
            {
                for (int i = 0; i < _lpList.Count; i++)
                {
                    var x = _lpList[i];
                    var lvi = new ListViewItem((i + 1).ToString());
                    lvi.SubItems.Add(x.MaLoaiPhong.ToString());
                    lvi.SubItems.Add(x.TenLoaiPhong);
                    lvi.SubItems.Add(x.PhanTramGiamGia.ToString("0.##") + "%");
                    lvi.SubItems.Add(x.GiaTheoDem.ToString("N0"));
                    lvi.SubItems.Add(x.GiaSauGiam.ToString("N0"));
                    lv.Items.Add(lvi);
                }
            }
            else
            {
                for (int i = 0; i < _hdList.Count; i++)
                {
                    var x = _hdList[i];
                    var lvi = new ListViewItem((i + 1).ToString());
                    lvi.SubItems.Add(x.MucHoaDonToiThieu.ToString("N0"));
                    lvi.SubItems.Add(x.SoTienGiam.ToString("N0"));
                    lv.Items.Add(lvi);
                }
            }
        }

        private void PickLP()
        {
            ChonDuLieu.Ma = null;
            using var f = new FrmChon("Chọn loại phòng", kw => _bus.SearchLoaiPhong(kw),
                new (string, string, string?)[]
                {
                    ("Mã", "MaLoaiPhong", null),
                    ("Tên loại phòng", "TenLoaiPhong", null),
                    ("Giá đêm", "GiaTheoDem", "N0"),
                    ("Số người", "SoNguoiToiDa", "N0")
                }, "MaLoaiPhong");
            if (f.ShowDialog(this) == DialogResult.OK && ChonDuLieu.Ma.HasValue)
            {
                _lpChon = _bus.TimLoaiPhong(ChonDuLieu.Ma.Value);
                if (_lpChon != null)
                {
                    txtMaLP.Text = _lpChon.MaLoaiPhong.ToString();
                    txtTenLP.Text = _lpChon.TenLoaiPhong;
                    numPT.Focus();
                }
            }
        }

        private void TimLP()
        {
            if (!int.TryParse(txtMaLP.Text, out int ma)) { _lpChon = null; txtTenLP.Clear(); return; }
            _lpChon = _bus.TimLoaiPhong(ma);
            txtTenLP.Text = _lpChon?.TenLoaiPhong ?? "(Không tìm thấy)";
        }

        private void OnThemLP()
        {
            if (_lpChon == null) { MessageBox.Show("Hãy chọn loại phòng hợp lệ."); return; }
            if (numPT.Value <= 0 || numPT.Value > 100) { MessageBox.Show("% giảm phải từ > 0 đến 100."); return; }
            var cu = _lpList.FirstOrDefault(x => x.MaLoaiPhong == _lpChon.MaLoaiPhong);
            if (cu != null) cu.PhanTramGiamGia = numPT.Value;
            else _lpList.Add(new KMTheoLoaiPhongDto
            {
                MaLoaiPhong = _lpChon.MaLoaiPhong,
                TenLoaiPhong = _lpChon.TenLoaiPhong,
                GiaTheoDem = _lpChon.GiaTheoDem,
                PhanTramGiamGia = numPT.Value
            });
            RefreshDetail();
        }

        private void OnThemMucHD()
        {
            if (numMucHD.Value <= 0 || numSoTienGiam.Value <= 0) { MessageBox.Show("Mức hóa đơn và số tiền giảm phải > 0."); return; }
            var cu = _hdList.FirstOrDefault(x => x.MucHoaDonToiThieu == numMucHD.Value);
            if (cu != null) cu.SoTienGiam = numSoTienGiam.Value;
            else _hdList.Add(new KMTheoHoaDonDto { MucHoaDonToiThieu = numMucHD.Value, SoTienGiam = numSoTienGiam.Value });
            _hdList = _hdList.OrderBy(x => x.MucHoaDonToiThieu).ToList();
            RefreshDetail();
        }

        private void OnXoaDong()
        {
            if (lv.SelectedIndices.Count == 0) return;
            int idx = lv.SelectedIndices[0];
            if (LaLoaiPhong && idx < _lpList.Count) _lpList.RemoveAt(idx);
            else if (!LaLoaiPhong && idx < _hdList.Count) _hdList.RemoveAt(idx);
            RefreshDetail();
        }

        private CTKhuyenMaiDto ReadDto() => new()
        {
            MaCTKM = int.TryParse(txtMa.Text, out int ma) ? ma : 0,
            TenCTKM = txtTen.Text,
            LoaiKhuyenMai = cboLoai.SelectedItem?.ToString() ?? "LOAI_PHONG",
            NgayBatDau = dtBatDau.Value,
            NgayKetThuc = dtKetThuc.Value,
            MoTa = txtMoTa.Text
        };

        private void OnAdd()
        {
            string err = _bus.Add(ReadDto(), _lpList, _hdList);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Thêm chương trình khuyến mãi thành công.");
            RefreshGrid();
            ClearForm();
        }

        private void OnUpdate()
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn chương trình cần sửa."); return; }
            string err = _bus.Update(ReadDto(), _lpList, _hdList);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            RefreshGrid();
        }

        private void OnCancel()
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show("Hủy chương trình khuyến mãi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Cancel(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            RefreshGrid();
        }

        private void OnDelete()
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa chương trình \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            RefreshGrid();
            ClearForm();
        }
    }
}
