using System.Collections;
using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Kho
{
    public class FrmNhapVatTu : Form
    {
        private readonly PhieuNhapBUS _bus = new();
        private readonly List<ChiTietPhieuNhapDto> _gio = new();
        private VatTuDto? _vtChon;
        private int? _maNCC;

        private TextBox txtNgay = null!, txtTrangThai = null!, txtMaNV = null!, txtTenNV = null!;
        private TextBox txtMaNCC = null!, txtTenNCC = null!, txtGhiChu = null!;
        private TextBox txtMaVT = null!, txtTenVT = null!, txtTon = null!, txtGiaNhap = null!;
        private NumericUpDown numSL = null!;
        private Label lblTong = null!;
        private ListView lv = null!;

        public FrmNhapVatTu()
        {
            InitializeUI();
            DgvHelper.FormatListView(lv);
            Load += (_, _) => { _bus.LoadData(); ResetForm(); };
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            pnlTitle.Controls.Add(UiTheme.CreatePageTitle("LẬP PHIẾU NHẬP VẬT TƯ KHÁCH SẠN", 16, 11));

            var grpInfo = new GroupBox { Dock = DockStyle.Top, Height = 128, BackColor = Color.White, Text = "Thông tin phiếu nhập" };
            txtNgay = ReadBox(100, 26, 150);
            txtTrangThai = ReadBox(345, 26, 150);
            txtMaNV = ReadBox(580, 26, 65);
            txtTenNV = ReadBox(652, 26, 220);

            txtMaNCC = new TextBox { Location = new Point(100, 66), Size = new Size(65, 26) };
            txtMaNCC.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaNCC.Leave += (_, _) => TimNCC();
            var btnPickNCC = new Button { Text = "...", Location = new Point(170, 65), Size = new Size(34, 27), Cursor = Cursors.Hand };
            btnPickNCC.Click += (_, _) => PickNCC();
            txtTenNCC = ReadBox(210, 66, 285);
            txtGhiChu = new TextBox { Location = new Point(580, 66), Size = new Size(292, 26) };

            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 890, 26, 100, 66);
            btnMoi.Click += (_, _) => ResetForm();

            grpInfo.Controls.AddRange(new Control[]
            {
                new Label { Text = "Ngày lập", Location = new Point(16, 30), AutoSize = true }, txtNgay,
                new Label { Text = "Trạng thái", Location = new Point(265, 30), AutoSize = true }, txtTrangThai,
                new Label { Text = "Nhân viên", Location = new Point(508, 30), AutoSize = true }, txtMaNV, txtTenNV,
                new Label { Text = "Nhà CC", Location = new Point(16, 70), AutoSize = true }, txtMaNCC, btnPickNCC, txtTenNCC,
                new Label { Text = "Ghi chú", Location = new Point(508, 70), AutoSize = true }, txtGhiChu,
                btnMoi
            });

            var grpItem = new GroupBox { Dock = DockStyle.Top, Height = 82, BackColor = Color.White, Text = "Thêm vật tư vào phiếu" };
            txtMaVT = new TextBox { Location = new Point(100, 32), Size = new Size(65, 26) };
            txtMaVT.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaVT.Leave += (_, _) => TimVT();
            var btnPickVT = new Button { Text = "...", Location = new Point(170, 31), Size = new Size(34, 27), Cursor = Cursors.Hand };
            btnPickVT.Click += (_, _) => PickVT();
            txtTenVT = ReadBox(210, 32, 235);
            txtTon = ReadBox(495, 32, 70);
            txtGiaNhap = ReadBox(635, 32, 100);
            numSL = new NumericUpDown { Location = new Point(775, 32), Size = new Size(70, 26), Minimum = 1, Maximum = 99999, Value = 1 };
            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 855, 29, 78, 32);
            var btnXoa = MakeBtn("Xóa dòng", Color.FromArgb(231, 76, 60), 940, 29, 92, 32);
            btnThem.Click += (_, _) => OnThemVT();
            btnXoa.Click += (_, _) => OnXoaDong();

            grpItem.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã vật tư", Location = new Point(16, 36), AutoSize = true }, txtMaVT, btnPickVT, txtTenVT,
                new Label { Text = "Tồn", Location = new Point(458, 36), AutoSize = true }, txtTon,
                new Label { Text = "Giá nhập", Location = new Point(575, 36), AutoSize = true }, txtGiaNhap,
                new Label { Text = "SL", Location = new Point(745, 36), AutoSize = true }, numSL, btnThem, btnXoa
            });

            lv = new ListView { Dock = DockStyle.Fill };
            lv.Columns.Add("STT", 55);
            lv.Columns.Add("Mã VT", 80);
            lv.Columns.Add("Tên vật tư", 340);
            lv.Columns.Add("ĐVT", 90);
            lv.Columns.Add("Số lượng", 100, HorizontalAlignment.Right);
            lv.Columns.Add("Đơn giá nhập", 130, HorizontalAlignment.Right);
            lv.Columns.Add("Thành tiền", 145, HorizontalAlignment.Right);

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White, Padding = new Padding(14) };
            lblTong = new Label { Text = "Tổng tiền phiếu nhập: 0 đ", Location = new Point(16, 19), AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(220, 53, 69) };
            var btnImportExcel = MakeBtn("Nhập từ Excel", UiTheme.GoldButton, 625, 12, 175, 40);
            btnImportExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImportExcel.Click += (_, _) => OnImportExcel();
            var btnLuu = MakeBtn("Lưu phiếu nhập", Color.FromArgb(16, 124, 65), 810, 12, 180, 40);
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.Click += (_, _) => OnLuu();
            pnlBot.Controls.AddRange(new Control[] { lblTong, btnImportExcel, btnLuu });

            Controls.Add(lv);
            Controls.Add(pnlBot);
            Controls.Add(grpItem);
            Controls.Add(grpInfo);
            Controls.Add(pnlTitle);
        }

        private static TextBox ReadBox(int x, int y, int w) => new()
        {
            Location = new Point(x, y),
            Size = new Size(w, 26),
            ReadOnly = true,
            BackColor = Color.FromArgb(236, 240, 241),
            TabStop = false
        };

        private static Button MakeBtn(string text, Color c, int x, int y, int w, int h)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private int? Chon(string title, Func<string, IList> search, (string Header, string Prop, string? Fmt)[] cols, string keyProp)
        {
            ChonDuLieu.Ma = null;
            using var f = new FrmChon(title, search, cols, keyProp);
            f.ShowDialog(this);
            return ChonDuLieu.Ma;
        }

        private void PickNCC()
        {
            int? ma = Chon("Chọn nhà cung cấp", kw => _bus.SearchNhaCungCap(kw),
                new (string, string, string?)[] { ("Mã NCC", "MaNCC", null), ("Tên nhà cung cấp", "TenNCC", null), ("SĐT", "SoDienThoai", null), ("Địa chỉ", "DiaChi", null) }, "MaNCC");
            if (ma.HasValue) DatNCC(_bus.TimNhaCungCap(ma.Value));
        }

        private void TimNCC()
        {
            if (!int.TryParse(txtMaNCC.Text, out int ma)) { DatNCC(null); return; }
            var ncc = _bus.TimNhaCungCap(ma);
            if (ncc == null) { txtTenNCC.Text = "(Không tìm thấy)"; _maNCC = null; return; }
            DatNCC(ncc);
        }

        private void DatNCC(NhaCungCapDto? ncc)
        {
            if (ncc != null && _maNCC != null && _maNCC != ncc.MaNCC && _gio.Count > 0)
            {
                if (MessageBox.Show("Đổi nhà cung cấp sẽ xóa danh sách vật tư hiện tại. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    txtMaNCC.Text = _maNCC.ToString();
                    return;
                }
                _gio.Clear();
                RefreshCart();
            }
            _maNCC = ncc?.MaNCC;
            txtMaNCC.Text = ncc?.MaNCC.ToString() ?? "";
            txtTenNCC.Text = ncc?.TenNCC ?? "";
            DatVT(null);
        }

        private void PickVT()
        {
            if (_maNCC == null) { MessageBox.Show("Hãy chọn nhà cung cấp trước."); return; }
            int? ma = Chon("Chọn vật tư của nhà cung cấp", kw => _bus.SearchVatTuByNCC(_maNCC.Value, kw),
                new (string, string, string?)[] { ("Mã VT", "MaVT", null), ("Tên vật tư", "TenVT", null), ("ĐVT", "DonViTinh", null), ("Giá nhập TT", "DonGiaNhapThoaThuan", "N0"), ("Tồn", "SoLuongTon", "N0") }, "MaVT");
            if (ma.HasValue) { DatVT(_bus.TimVatTu(ma.Value)); numSL.Focus(); }
        }

        private void TimVT()
        {
            if (!int.TryParse(txtMaVT.Text, out int ma)) { DatVT(null); return; }
            var vt = _bus.TimVatTu(ma);
            if (vt == null || (_maNCC.HasValue && vt.MaNCC != _maNCC.Value))
            {
                DatVT(null);
                txtTenVT.Text = "(Không thuộc NCC hoặc không tồn tại)";
                return;
            }
            DatVT(vt);
        }

        private void DatVT(VatTuDto? vt)
        {
            _vtChon = vt;
            if (vt != null) txtMaVT.Text = vt.MaVT.ToString();
            else txtMaVT.Clear();
            txtTenVT.Text = vt?.TenVT ?? "";
            txtTon.Text = vt?.SoLuongTon.ToString("N0") ?? "";
            txtGiaNhap.Text = vt?.DonGiaNhapThoaThuan.ToString("N0") ?? "";
        }

        private void OnThemVT()
        {
            string err = _bus.ThemVaoGio(_gio, _vtChon, (int)numSL.Value);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            RefreshCart();
            numSL.Value = 1;
        }

        private void OnImportExcel()
        {
            if (_maNCC == null)
            {
                MessageBox.Show("Hãy chọn nhà cung cấp trước khi nhập danh sách vật tư từ Excel.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new FrmImportExcel(ExcelImportCatalog.ForPhieuNhap(_bus, _maNCC.Value, txtTenNCC.Text, _gio));
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ImportedCount > 0)
                RefreshCart();
        }

        private void OnXoaDong()
        {
            if (lv.SelectedIndices.Count == 0) return;
            _gio.RemoveAt(lv.SelectedIndices[0]);
            RefreshCart();
        }

        private void RefreshCart()
        {
            lv.Items.Clear();
            for (int i = 0; i < _gio.Count; i++)
            {
                var ct = _gio[i];
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(ct.MaVT.ToString());
                lvi.SubItems.Add(ct.TenVT);
                lvi.SubItems.Add(ct.DonViTinh);
                lvi.SubItems.Add(ct.SoLuong.ToString("N0"));
                lvi.SubItems.Add(ct.DonGiaNhap.ToString("N0"));
                lvi.SubItems.Add(ct.ThanhTien.ToString("N0"));
                lv.Items.Add(lvi);
            }
            lblTong.Text = $"Tổng tiền phiếu nhập: {_gio.Sum(x => x.ThanhTien):N0} đ";
        }

        private void ResetForm()
        {
            _gio.Clear();
            _maNCC = null;
            _vtChon = null;
            txtNgay.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtTrangThai.Text = "CHO_XAC_NHAN";
            txtMaNV.Text = AuthSession.CurrentUser?.MaNV.ToString() ?? "";
            txtTenNV.Text = AuthSession.CurrentUser?.HoTen ?? "";
            txtMaNCC.Clear(); txtTenNCC.Clear(); txtGhiChu.Clear();
            DatVT(null);
            RefreshCart();
        }

        private void OnLuu()
        {
            var pn = new PhieuNhapDto
            {
                MaNCC = _maNCC ?? 0,
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim()
            };
            string err = _bus.LapPhieuNhap(pn, _gio);
            if (err != "") { MessageBox.Show(err, "Không thể lưu phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show($"Đã lập phiếu nhập #{pn.MaPN} (Chờ quản lý duyệt)!\nTổng tiền: {pn.TongTien:N0} đ", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm();
        }
    }
}
