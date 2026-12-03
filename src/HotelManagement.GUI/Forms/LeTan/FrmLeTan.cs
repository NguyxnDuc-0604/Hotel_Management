using System.Collections;
using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.LeTan
{
    public class FrmLeTan : Form
    {
        private readonly HoaDonBUS _bus = new();
        private readonly KhachHangBUS _khBus = new();
        private readonly List<ChiTietHoaDonDto> _gio = new();
        private PhongDto? _phongChon;
        private DichVuDto? _dvChon;
        private DatPhongDto? _dpChon;
        private HoaDonDto? _hoaDonDaLuu;
        private List<ChiTietHoaDonDto> _chiTietDaLuu = new();

        private TextBox txtMaHD = null!, txtNgay = null!, txtMaNV = null!, txtTenNV = null!;
        private TextBox txtMaDP = null!, txtInfoDP = null!, txtMaKH = null!, txtTenKH = null!, txtSDTKH = null!;
        private TextBox txtMaPhong = null!, txtTenPhong = null!, txtGiaPhong = null!, txtGiamPhong = null!;
        private TextBox txtMaDV = null!, txtTenDV = null!, txtGiaDV = null!;
        private RadioButton rbTheoDem = null!, rbTheoGio = null!;
        private NumericUpDown numSoDem = null!, numSLDV = null!;
        private ComboBox cboThanhToan = null!;
        private TextBox txtDiemQuyDoi = null!;
        private Label lblDiemHienCo = null!, lblTamTinh = null!, lblTongGiamGia = null!, lblVatText = null!, lblVAT = null!, lblCocTru = null!, lblTong = null!;
        private ListView lv = null!;
        private Button btnLuu = null!, btnXuatPDF = null!;

        public FrmLeTan()
        {
            InitializeUI();
            DgvHelper.FormatListView(lv);
            Load += (_, _) =>
            {
                _bus.LoadData();
                _khBus.LoadData();
                ResetForm();
            };
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTitle = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            var lblTitle = UiTheme.CreatePageTitle("TRẢ PHÒNG & LẬP HÓA ĐƠN KHÁCH SẠN (POS)", 16, 11);
            pnlTitle.Controls.Add(lblTitle);

            // Group Info
            var grpInfo = new GroupBox { Dock = DockStyle.Top, Height = 152, BackColor = Color.White, Text = "Thông tin hóa đơn & Đặt phòng" };
            txtMaHD = ReadOnlyBox(95, 26, 95);
            txtNgay = ReadOnlyBox(270, 26, 165);
            txtMaNV = ReadOnlyBox(95, 64, 75);
            txtTenNV = ReadOnlyBox(178, 64, 257);

            txtMaDP = new TextBox { Location = new Point(95, 102), Size = new Size(75, 26) };
            txtMaDP.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaDP.Leave += (_, _) => TimDP();
            var btnPickDP = SmallBtn("...", 174, 101);
            btnPickDP.Click += (_, _) => PickDP();
            txtInfoDP = ReadOnlyBox(212, 102, 223);

            txtMaKH = new TextBox { Location = new Point(545, 26), Size = new Size(75, 26) };
            txtMaKH.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaKH.Leave += (_, _) => TimKH();
            var btnPickKH = SmallBtn("...", 624, 25);
            btnPickKH.Click += (_, _) => PickKH();
            txtTenKH = ReadOnlyBox(545, 64, 245);
            txtSDTKH = ReadOnlyBox(545, 102, 245);

            var btnThemKhach = new Button
            {
                Text = "Thêm khách\nmới",
                Location = new Point(805, 26),
                Size = new Size(105, 64),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThemKhach.FlatAppearance.BorderSize = 0;
            btnThemKhach.Click += BtnThemKhach_Click;

            var btnMoi = new Button
            {
                Text = "Làm mới",
                Location = new Point(805, 98),
                Size = new Size(105, 34),
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnMoi.FlatAppearance.BorderSize = 0;
            btnMoi.Click += (_, _) => { _hoaDonDaLuu = null; _chiTietDaLuu.Clear(); ResetForm(); };

            grpInfo.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã HĐ", Location = new Point(16, 30), AutoSize = true }, txtMaHD,
                new Label { Text = "Ngày lập", Location = new Point(202, 30), AutoSize = true }, txtNgay,
                new Label { Text = "Lễ tân", Location = new Point(16, 68), AutoSize = true }, txtMaNV, txtTenNV,
                new Label { Text = "Đặt phòng", Location = new Point(16, 106), AutoSize = true }, txtMaDP, btnPickDP, txtInfoDP,
                new Label { Text = "Khách hàng", Location = new Point(455, 30), AutoSize = true }, txtMaKH, btnPickKH,
                new Label { Text = "Họ tên", Location = new Point(455, 68), AutoSize = true }, txtTenKH,
                new Label { Text = "SĐT", Location = new Point(455, 106), AutoSize = true }, txtSDTKH,
                btnThemKhach, btnMoi
            });

            // Group Item (Add Room + Add Service)
            var grpItem = new GroupBox { Dock = DockStyle.Top, Height = 112, BackColor = Color.White, Text = "Thêm tiền phòng & dịch vụ sử dụng" };
            txtMaPhong = new TextBox { Location = new Point(95, 26), Size = new Size(65, 26) };
            txtMaPhong.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaPhong.Leave += (_, _) => TimPhong();
            var btnPickPhong = SmallBtn("...", 164, 25);
            btnPickPhong.Click += (_, _) => PickPhong();
            txtTenPhong = ReadOnlyBox(202, 26, 200);
            txtGiaPhong = ReadOnlyBox(410, 26, 105);
            txtGiamPhong = ReadOnlyBox(522, 26, 65);
            rbTheoDem = new RadioButton { Text = "Đêm", Location = new Point(598, 28), AutoSize = true, Checked = true };
            rbTheoGio = new RadioButton { Text = "Giờ", Location = new Point(655, 28), AutoSize = true };
            rbTheoDem.CheckedChanged += (_, _) => DatPhong(_phongChon);
            numSoDem = new NumericUpDown { Location = new Point(712, 26), Size = new Size(65, 26), Minimum = 1, Maximum = 365, Value = 1 };
            var btnThemPhong = ActionBtn("Thêm phòng", Color.FromArgb(26, 188, 156), 790, 24, 120);
            btnThemPhong.Click += (_, _) => OnThemPhong();

            txtMaDV = new TextBox { Location = new Point(95, 66), Size = new Size(65, 26) };
            txtMaDV.KeyPress += AddDialogHelper.DigitsOnly;
            txtMaDV.Leave += (_, _) => TimDV();
            var btnPickDV = SmallBtn("...", 164, 65);
            btnPickDV.Click += (_, _) => PickDV();
            txtTenDV = ReadOnlyBox(202, 66, 200);
            txtGiaDV = ReadOnlyBox(410, 66, 105);
            numSLDV = new NumericUpDown { Location = new Point(712, 66), Size = new Size(65, 26), Minimum = 1, Maximum = 999, Value = 1 };
            var btnThemDV = ActionBtn("Thêm dịch vụ", Color.FromArgb(52, 152, 219), 790, 64, 120);
            btnThemDV.Click += (_, _) => OnThemDV();

            var btnXoaDong = ActionBtn("Xóa dòng", Color.FromArgb(231, 76, 60), 922, 24, 95, 70);
            btnXoaDong.Click += (_, _) => OnXoaDong();

            grpItem.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã phòng", Location = new Point(16, 30), AutoSize = true }, txtMaPhong, btnPickPhong, txtTenPhong, txtGiaPhong, txtGiamPhong,
                rbTheoDem, rbTheoGio, numSoDem, btnThemPhong,
                new Label { Text = "Mã DV", Location = new Point(16, 70), AutoSize = true }, txtMaDV, btnPickDV, txtTenDV, txtGiaDV,
                new Label { Text = "Số lượng:", Location = new Point(640, 70), AutoSize = true }, numSLDV, btnThemDV, btnXoaDong
            });

            // ListView Cart
            lv = new ListView { Dock = DockStyle.Fill };
            lv.Columns.Add("STT", 50);
            lv.Columns.Add("Loại", 95);
            lv.Columns.Add("Hạng mục (Phòng / Dịch vụ)", 310);
            lv.Columns.Add("SL", 60, HorizontalAlignment.Right);
            lv.Columns.Add("Đơn giá", 115, HorizontalAlignment.Right);
            lv.Columns.Add("% giảm", 80, HorizontalAlignment.Right);
            lv.Columns.Add("Thành tiền", 130, HorizontalAlignment.Right);

            // Bottom Panel
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 152, BackColor = Color.White, Padding = new Padding(12) };
            lblDiemHienCo = new Label { Text = "0", Location = new Point(145, 16), Size = new Size(110, 22), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(13, 110, 253) };
            txtDiemQuyDoi = new TextBox { Location = new Point(145, 48), Size = new Size(135, 26), PlaceholderText = "Từ 100 điểm" };
            txtDiemQuyDoi.KeyPress += AddDialogHelper.DigitsOnly;
            txtDiemQuyDoi.TextChanged += (_, _) => CapNhatTong();
            cboThanhToan = new ComboBox { Location = new Point(145, 86), Size = new Size(160, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboThanhToan.Items.AddRange(new object[] { "TIEN_MAT", "CHUYEN_KHOAN", "THE", "KHAC" });
            cboThanhToan.SelectedIndex = 0;

            lblTamTinh = RightValueLabel(460, 14);
            lblTongGiamGia = RightValueLabel(460, 42);
            lblVatText = new Label { Text = "VAT (10%):", Location = new Point(350, 70), AutoSize = true };
            lblVAT = RightValueLabel(460, 70);
            lblCocTru = RightValueLabel(460, 98);
            lblTong = new Label
            {
                Location = new Point(660, 18),
                Size = new Size(210, 40),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69),
                TextAlign = ContentAlignment.MiddleRight,
                Text = "0 đ"
            };

            btnLuu = new Button
            {
                Text = "Lưu & Thanh toán",
                Location = new Point(675, 68),
                Size = new Size(170, 46),
                BackColor = Color.FromArgb(16, 124, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += (_, _) => OnLuu();

            btnXuatPDF = new Button
            {
                Text = "Xuất PDF",
                Location = new Point(855, 68),
                Size = new Size(115, 46),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnXuatPDF.FlatAppearance.BorderSize = 0;
            btnXuatPDF.Click += (_, _) => XuatHoaDonPDF();

            pnlBottom.Controls.AddRange(new Control[]
            {
                new Label { Text = "Điểm hiện có:", Location = new Point(16, 16), AutoSize = true }, lblDiemHienCo,
                new Label { Text = "Quy đổi điểm:", Location = new Point(16, 52), AutoSize = true }, txtDiemQuyDoi,
                new Label { Text = "PT thanh toán:", Location = new Point(16, 90), AutoSize = true }, cboThanhToan,
                new Label { Text = "Tạm tính:", Location = new Point(350, 14), AutoSize = true }, lblTamTinh,
                new Label { Text = "Tổng giảm:", Location = new Point(350, 42), AutoSize = true }, lblTongGiamGia,
                lblVatText, lblVAT,
                new Label { Text = "Tiền cọc trừ:", Location = new Point(350, 98), AutoSize = true }, lblCocTru,
                new Label { Text = "TỔNG THANH TOÁN", Location = new Point(665, 2), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, lblTong,
                btnLuu, btnXuatPDF
            });

            Controls.Add(lv);
            Controls.Add(pnlBottom);
            Controls.Add(grpItem);
            Controls.Add(grpInfo);
            Controls.Add(pnlTitle);
        }

        private static TextBox ReadOnlyBox(int x, int y, int w) => new()
        {
            Location = new Point(x, y),
            Size = new Size(w, 26),
            ReadOnly = true,
            BackColor = Color.FromArgb(236, 240, 241),
            TabStop = false
        };

        private static Button SmallBtn(string t, int x, int y) => new()
        {
            Text = t,
            Location = new Point(x, y),
            Size = new Size(34, 27),
            Cursor = Cursors.Hand
        };

        private static Button ActionBtn(string t, Color c, int x, int y, int w, int h = 30)
        {
            var b = new Button { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static Label RightValueLabel(int x, int y) => new()
        {
            Location = new Point(x, y),
            Size = new Size(155, 22),
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Text = "0 đ"
        };

        private int? Chon(string title, Func<string, IList> search, (string Header, string Prop, string? Fmt)[] cols, string keyProp)
        {
            ChonDuLieu.Ma = null;
            using var f = new FrmChon(title, search, cols, keyProp);
            f.ShowDialog(this);
            return ChonDuLieu.Ma;
        }

        private void PickDP()
        {
            int? ma = Chon("Chọn phiếu đặt phòng đang lưu trú / chờ check-out", kw => _bus.SearchDatPhongDangO(kw),
                new (string, string, string?)[]
                {
                    ("Mã ĐP", "MaDP", null),
                    ("Phòng", "SoPhong", null),
                    ("Loại phòng", "TenLoaiPhong", null),
                    ("Khách hàng", "TenKH", null),
                    ("SĐT", "SoDienThoaiKH", null),
                    ("Tiền cọc", "TienCoc", "N0"),
                    ("Trạng thái", "TrangThai", null)
                }, "MaDP");
            if (ma.HasValue) DatBooking(_bus.TimDatPhong(ma.Value));
        }

        private void TimDP()
        {
            if (!int.TryParse(txtMaDP.Text, out int ma)) { DatBooking(null); return; }
            DatBooking(_bus.TimDatPhong(ma));
        }

        private void DatBooking(DatPhongDto? dp)
        {
            _dpChon = dp;
            if (dp == null)
            {
                txtMaDP.Clear();
                txtInfoDP.Clear();
                CapNhatTong();
                return;
            }
            txtMaDP.Text = dp.MaDP.ToString();
            txtInfoDP.Text = $"P.{dp.SoPhong} ({dp.SoDemDuKien} đêm, cọc {dp.TienCoc:N0}đ)";
            DatKhachHang(_bus.TimKhachHang(dp.MaKH));

            var phong = _bus.TimPhong(dp.MaPhong);
            if (phong != null)
            {
                DatPhong(phong);
                if (!_gio.Any(x => x.LoaiMuc == "TIEN_PHONG" && x.MaPhong == phong.MaPhong))
                {
                    _bus.ThemPhongVaoGio(_gio, phong, dp.SoDemDuKien, tinhTheoGio: false);
                    RefreshCart();
                }
            }
            CapNhatTong();
        }

        private void PickKH()
        {
            int? ma = Chon("Chọn khách hàng", kw => _bus.SearchKhachHang(kw),
                new (string, string, string?)[]
                {
                    ("Mã KH", "MaKH", null),
                    ("Họ tên", "HoTen", null),
                    ("SĐT", "SoDienThoai", null),
                    ("CCCD", "CCCD", null),
                    ("Điểm", "DiemTichLuy", "N0")
                }, "MaKH");
            if (ma.HasValue) DatKhachHang(_bus.TimKhachHang(ma.Value));
        }

        private void TimKH()
        {
            if (!int.TryParse(txtMaKH.Text, out int ma)) { DatKhachHang(null); return; }
            var kh = _bus.TimKhachHang(ma);
            if (kh == null) { txtTenKH.Text = "(Không tìm thấy)"; txtSDTKH.Clear(); return; }
            DatKhachHang(kh);
        }

        private void DatKhachHang(KhachHangDto? kh)
        {
            txtMaKH.Text = kh?.MaKH.ToString() ?? "";
            txtTenKH.Text = kh?.HoTen ?? "Khách lẻ";
            txtSDTKH.Text = kh?.SoDienThoai ?? "";
            lblDiemHienCo.Text = kh == null ? "0" : kh.DiemTichLuy.ToString("N0");
            txtDiemQuyDoi.Enabled = kh != null;
            if (kh == null) txtDiemQuyDoi.Clear();
            CapNhatTong();
        }

        private void PickPhong()
        {
            int? ma = Chon("Chọn phòng", kw => _bus.SearchPhongChoThanhToan(kw),
                new (string, string, string?)[]
                {
                    ("Mã", "MaPhong", null),
                    ("Số phòng", "SoPhong", null),
                    ("Tầng", "Tang", null),
                    ("Loại phòng", "TenLoaiPhong", null),
                    ("Giá đêm", "GiaTheoDem", "N0"),
                    ("Giá giờ", "GiaTheoGio", "N0"),
                    ("Trạng thái", "TrangThai", null)
                }, "MaPhong");
            if (ma.HasValue) { DatPhong(_bus.TimPhong(ma.Value)); numSoDem.Focus(); }
        }

        private void TimPhong()
        {
            if (!int.TryParse(txtMaPhong.Text, out int ma)) { DatPhong(null); return; }
            var p = _bus.TimPhong(ma);
            DatPhong(p);
            if (p == null) txtTenPhong.Text = "(Không tìm thấy)";
        }

        private void DatPhong(PhongDto? p)
        {
            _phongChon = p;
            if (p != null) txtMaPhong.Text = p.MaPhong.ToString();
            txtTenPhong.Text = p?.TenHienThi ?? "";
            decimal gia = p == null ? 0 : (rbTheoGio.Checked ? p.GiaTheoGio : p.GiaTheoDem);
            txtGiaPhong.Text = p == null ? "" : gia.ToString("N0");
            var km = p == null || rbTheoGio.Checked ? (MaCTKM: (int?)null, PhanTram: 0m) : _bus.UuDaiLoaiPhong(p.MaLoaiPhong);
            txtGiamPhong.Text = km.MaCTKM.HasValue ? km.PhanTram.ToString("0.##") + "%" : "";
        }

        private void PickDV()
        {
            int? ma = Chon("Chọn dịch vụ / Minibar", kw => _bus.SearchDichVu(kw),
                new (string, string, string?)[]
                {
                    ("Mã DV", "MaDV", null),
                    ("Tên dịch vụ", "TenDV", null),
                    ("Loại", "LoaiDV", null),
                    ("ĐVT", "DonViTinh", null),
                    ("Đơn giá", "DonGia", "N0")
                }, "MaDV");
            if (ma.HasValue) { DatDV(_bus.TimDichVu(ma.Value)); numSLDV.Focus(); }
        }

        private void TimDV()
        {
            if (!int.TryParse(txtMaDV.Text, out int ma)) { DatDV(null); return; }
            var dv = _bus.TimDichVu(ma);
            DatDV(dv);
            if (dv == null) txtTenDV.Text = "(Không tìm thấy)";
        }

        private void DatDV(DichVuDto? dv)
        {
            _dvChon = dv;
            if (dv != null) txtMaDV.Text = dv.MaDV.ToString();
            txtTenDV.Text = dv?.TenDV ?? "";
            txtGiaDV.Text = dv?.DonGia.ToString("N0") ?? "";
        }

        private void OnThemPhong()
        {
            if (_phongChon == null && int.TryParse(txtMaPhong.Text, out int ma))
                _phongChon = _bus.TimPhong(ma);
            string err = _bus.ThemPhongVaoGio(_gio, _phongChon, (int)numSoDem.Value, rbTheoGio.Checked);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            RefreshCart();
            numSoDem.Value = 1;
        }

        private void OnThemDV()
        {
            if (_dvChon == null && int.TryParse(txtMaDV.Text, out int ma))
                _dvChon = _bus.TimDichVu(ma);
            string err = _bus.ThemDichVuVaoGio(_gio, _dvChon, (int)numSLDV.Value);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            RefreshCart();
            numSLDV.Value = 1;
        }

        private void OnXoaDong()
        {
            if (lv.SelectedIndices.Count == 0) return;
            _bus.XoaKhoiGio(_gio, lv.SelectedIndices[0]);
            RefreshCart();
        }

        private void RefreshCart()
        {
            lv.Items.Clear();
            for (int i = 0; i < _gio.Count; i++)
            {
                var ct = _gio[i];
                var lvi = new ListViewItem((i + 1).ToString());
                lvi.SubItems.Add(ct.LoaiMuc == "TIEN_PHONG" ? "Tiền phòng" : "Dịch vụ");
                lvi.SubItems.Add(ct.TenMuc);
                lvi.SubItems.Add(ct.SoLuong.ToString("N0"));
                lvi.SubItems.Add(ct.DonGia.ToString("N0"));
                lvi.SubItems.Add(ct.PhanTramGiamGia.ToString("0.##") + "%");
                lvi.SubItems.Add(ct.ThanhTien.ToString("N0"));
                lv.Items.Add(lvi);
            }
            CapNhatTong();
        }

        private int ReadDiem() => int.TryParse(txtDiemQuyDoi.Text, out int d) ? d : 0;

        private void CapNhatTong()
        {
            decimal coc = _dpChon?.TienCoc ?? 0m;
            var t = _bus.XemTruoc(_gio, ReadDiem(), coc);
            lblTamTinh.Text = t.TamTinh.ToString("N0") + " đ";
            lblTongGiamGia.Text = "-" + (t.TienGiamHD + t.TienGiamDiem).ToString("N0") + " đ";
            lblVatText.Text = $"VAT ({_bus.TyLeVAT:0.##}%):";
            lblVAT.Text = t.VAT.ToString("N0") + " đ";
            lblCocTru.Text = "-" + t.CocDaTru.ToString("N0") + " đ";
            lblTong.Text = t.Tong.ToString("N0") + " đ";
        }

        private void BtnThemKhach_Click(object? sender, EventArgs e)
        {
            _khBus.LoadData();
            using var f = new FrmThemKhachHang(_khBus);
            if (f.ShowDialog(this) == DialogResult.OK && f.AddedCustomer != null)
            {
                _bus.LoadData();
                DatKhachHang(f.AddedCustomer);
            }
        }

        private void ResetForm()
        {
            _gio.Clear();
            _dpChon = null;
            _phongChon = null;
            _dvChon = null;
            txtMaHD.Text = "(Tự động)";
            txtNgay.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtMaNV.Text = AuthSession.CurrentUser?.MaNV.ToString() ?? "";
            txtTenNV.Text = AuthSession.CurrentUser?.HoTen ?? "";
            txtMaDP.Clear(); txtInfoDP.Clear();
            txtMaPhong.Clear(); txtTenPhong.Clear(); txtGiaPhong.Clear(); txtGiamPhong.Clear();
            txtMaDV.Clear(); txtTenDV.Clear(); txtGiaDV.Clear();
            DatKhachHang(null);
            cboThanhToan.SelectedIndex = 0;
            btnLuu.Enabled = true;
            btnXuatPDF.Enabled = _hoaDonDaLuu != null;
            RefreshCart();
        }

        private void OnLuu()
        {
            var hd = new HoaDonDto
            {
                MaDP = _dpChon?.MaDP,
                MaNV = AuthSession.CurrentUser?.MaNV ?? 0,
                MaKH = int.TryParse(txtMaKH.Text, out int kh) ? kh : null,
                DiemSuDung = ReadDiem(),
                TienCocDaTru = _dpChon?.TienCoc ?? 0m,
                PhuongThucThanhToan = cboThanhToan.SelectedItem?.ToString()
            };

            string err = _bus.LapHoaDon(hd, _gio);
            if (err != "")
            {
                MessageBox.Show(err, "Không thể lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _hoaDonDaLuu = hd;
            _chiTietDaLuu = _gio.ToList();
            txtMaHD.Text = hd.MaHD.ToString();
            btnLuu.Enabled = false;
            btnXuatPDF.Enabled = true;

            MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: #{hd.MaHD}\nTổng thanh toán: {hd.TongThanhToan:N0} đ\nĐiểm được cộng: +{hd.DiemDuocCong:N0}",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XuatHoaDonPDF()
        {
            if (_hoaDonDaLuu == null) return;
            if (HoaDonExportHelper.ExportToPdf(_hoaDonDaLuu, _chiTietDaLuu, out string path, out string err))
                MessageBox.Show($"Đã xuất hóa đơn PDF:\n{path}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(err, "Không xuất được PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
