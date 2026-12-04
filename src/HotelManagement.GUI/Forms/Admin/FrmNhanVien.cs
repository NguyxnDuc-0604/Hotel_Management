using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Admin
{
    public class FrmNhanVien : Form
    {
        private readonly NhanVienBUS _bus = new();
        private TextBox txtSearch = null!;
        private Label lblCount = null!;
        private DataGridView dgv = null!;
        private TextBox txtMa = null!, txtHoLot = null!, txtTen = null!, txtSDT = null!, txtTenDN = null!, txtMatKhau = null!, txtDiaChi = null!, txtTrangThai = null!;
        private ComboBox cboGioiTinh = null!, cboVaiTro = null!;
        private Button btnKhoaMoKhoa = null!;

        public FrmNhanVien()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            SetDefaults();
            Load += (_, _) => LoadData();
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ NHÂN VIÊN", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã NV, họ tên, tên ĐN, SĐT, vai trò..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 nhân viên)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "NhanVien", "DanhSach_NhanVien",
                () => ExcelImportCatalog.ForNhanVien(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã NV", Width = 70 },
                new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", Width = 170 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GioiTinh", HeaderText = "Giới tính", Width = 100 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "SĐT", Width = 110 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenDangNhap", HeaderText = "Tên ĐN", Width = 115 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenVaiTroHienThi", HeaderText = "Vai trò", Width = 140 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 110 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiaChi", HeaderText = "Địa chỉ", Width = 160 }
            );
            dgv.SelectionChanged += Dgv_SelectionChanged;

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 205, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(95, 14), Size = new Size(100, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtHoLot = new TextBox { Location = new Point(290, 14), Size = new Size(170, 26) };
            txtTen = new TextBox { Location = new Point(530, 14), Size = new Size(130, 26) };
            cboGioiTinh = new ComboBox { Location = new Point(755, 14), Size = new Size(155, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new object[] { "NAM", "NU", "KHONG_CONG_BO" });

            txtSDT = new TextBox { Location = new Point(95, 52), Size = new Size(140, 26), MaxLength = 10 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            txtTenDN = new TextBox { Location = new Point(340, 52), Size = new Size(160, 26) };
            txtMatKhau = new TextBox { Location = new Point(625, 52), Size = new Size(160, 26), PasswordChar = '●', PlaceholderText = "Để trống nếu giữ nguyên" };
            txtTrangThai = new TextBox { Location = new Point(880, 52), Size = new Size(130, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            cboVaiTro = new ComboBox { Location = new Point(95, 90), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new object[] { VaiTroConstants.ADMIN, VaiTroConstants.QUAN_LY, VaiTroConstants.LE_TAN, VaiTroConstants.NHAN_VIEN_KHO });
            txtDiaChi = new TextBox { Location = new Point(340, 90), Size = new Size(670, 26) };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã NV", Location = new Point(16, 18), AutoSize = true }, txtMa,
                new Label { Text = "Họ lót", Location = new Point(220, 18), AutoSize = true }, txtHoLot,
                new Label { Text = "Tên", Location = new Point(485, 18), AutoSize = true }, txtTen,
                new Label { Text = "Giới tính", Location = new Point(680, 18), AutoSize = true }, cboGioiTinh,
                new Label { Text = "SĐT", Location = new Point(16, 56), AutoSize = true }, txtSDT,
                new Label { Text = "Tên ĐN", Location = new Point(265, 56), AutoSize = true }, txtTenDN,
                new Label { Text = "Mật khẩu mới", Location = new Point(520, 56), AutoSize = true }, txtMatKhau,
                new Label { Text = "Trạng thái", Location = new Point(800, 56), AutoSize = true }, txtTrangThai,
                new Label { Text = "Vai trò", Location = new Point(16, 94), AutoSize = true }, cboVaiTro,
                new Label { Text = "Địa chỉ", Location = new Point(285, 94), AutoSize = true }, txtDiaChi
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnKhoaMoKhoa = MakeBtn("Khóa / Mở khóa", Color.FromArgb(230, 126, 34), 244, 145);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 403);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 517);

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnKhoaMoKhoa.Click += BtnKhoaMoKhoa_Click;
            btnXoa.Click += BtnXoa_Click;
            btnMoi.Click += (_, _) => ClearForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnKhoaMoKhoa, btnXoa, btnMoi });

            Controls.Add(dgv);
            Controls.Add(pnlInput);
            Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color color, int x, int w = 104)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, 142),
                Size = new Size(w, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void SetDefaults()
        {
            cboGioiTinh.SelectedIndex = 2;
            cboVaiTro.SelectedIndex = 2;
            txtTrangThai.Text = "HOAT_DONG";
            btnKhoaMoKhoa.Text = "Khóa / Mở khóa";
        }

        private void LoadData()
        {
            _bus.LoadData();
            ShowData(_bus.GetAll());
        }

        private void ShowData(List<NhanVienDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} nhân viên)";
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not NhanVienDto n) return;
            txtMa.Text = n.MaNV.ToString();
            txtHoLot.Text = n.HoLot;
            txtTen.Text = n.Ten;
            cboGioiTinh.SelectedItem = n.GioiTinh;
            txtSDT.Text = n.SoDienThoai ?? "";
            txtTenDN.Text = n.TenDangNhap;
            txtMatKhau.Clear();
            txtDiaChi.Text = n.DiaChi ?? "";
            cboVaiTro.SelectedItem = n.VaiTro;
            txtTrangThai.Text = n.TrangThai;
            btnKhoaMoKhoa.Text = n.TrangThai == "HOAT_DONG" ? "Khóa tài khoản" : "Mở khóa";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtHoLot.Clear(); txtTen.Clear(); txtSDT.Clear();
            txtTenDN.Clear(); txtMatKhau.Clear(); txtDiaChi.Clear();
            SetDefaults();
            dgv.ClearSelection();
            txtHoLot.Focus();
        }

        private NhanVienDto ReadForm() => new()
        {
            MaNV = int.TryParse(txtMa.Text, out int ma) ? ma : 0,
            HoLot = txtHoLot.Text,
            Ten = txtTen.Text,
            GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "KHONG_CONG_BO",
            SoDienThoai = txtSDT.Text,
            DiaChi = txtDiaChi.Text,
            TenDangNhap = txtTenDN.Text,
            VaiTro = cboVaiTro.SelectedItem?.ToString() ?? VaiTroConstants.LE_TAN,
            TrangThai = string.IsNullOrWhiteSpace(txtTrangThai.Text) ? "HOAT_DONG" : txtTrangThai.Text
        };

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var f = new FrmThemNhanVien(_bus);
            if (f.ShowDialog(this) == DialogResult.OK)
                ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Hãy chọn một nhân viên trên danh sách để sửa.");
                return;
            }
            string err = _bus.Update(ReadForm(), txtMatKhau.Text);
            if (err != "")
            {
                MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Cập nhật thông tin nhân viên thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoaMoKhoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Hãy chọn một nhân viên để khóa hoặc mở khóa.");
                return;
            }
            int ma = int.Parse(txtMa.Text);
            string hanhDong = txtTrangThai.Text == "HOAT_DONG" ? "KHÓA" : "MỞ KHÓA";
            if (MessageBox.Show($"Bạn có chắc chắn muốn {hanhDong} tài khoản nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string err = _bus.ToggleTrangThai(ma);
            if (err != "")
            {
                MessageBox.Show(err, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa nhân viên \"{txtHoLot.Text} {txtTen.Text}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "")
            {
                MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
