using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmVatTu : Form
    {
        private readonly VatTuBUS _bus = new();
        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtDVT = null!, txtTon = null!, txtTrangThai = null!;
        private ComboBox cboNcc = null!;
        private NumericUpDown numGiaNhap = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnKhoa = null!;

        public FrmVatTu()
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
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ VẬT TƯ KHÁCH SẠN", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã, tên vật tư, NCC..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 vật tư)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "VatTu", "DanhSach_VatTu",
                () => ExcelImportCatalog.ForVatTu(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaVT", HeaderText = "Mã VT", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenVT", HeaderText = "Tên vật tư", Width = 260 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNCC", HeaderText = "Nhà cung cấp", Width = 220 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonViTinh", HeaderText = "ĐVT", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonGiaNhapThoaThuan", HeaderText = "Giá nhập TT", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaNhap", HeaderText = "Giá nhập gần nhất", Width = 125, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongTon", HeaderText = "Tồn kho", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 135 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not VatTuDto vt) return;
                txtMa.Text = vt.MaVT.ToString();
                txtTen.Text = vt.TenVT;
                cboNcc.SelectedValue = vt.MaNCC;
                txtDVT.Text = vt.DonViTinh;
                numGiaNhap.Value = vt.DonGiaNhapThoaThuan;
                txtTon.Text = vt.SoLuongTon.ToString("N0");
                txtTrangThai.Text = vt.TrangThai;
                btnKhoa.Text = vt.TrangThai == "DANG_SU_DUNG" ? "Ngừng dùng" : "Mở lại";
                btnKhoa.Enabled = true;
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 185, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(85, 16), Size = new Size(80, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(250, 16), Size = new Size(300, 26) };
            cboNcc = new ComboBox { Location = new Point(620, 16), Size = new Size(340, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            txtDVT = new TextBox { Location = new Point(85, 56), Size = new Size(120, 26) };
            numGiaNhap = new NumericUpDown { Location = new Point(310, 56), Size = new Size(150, 26), Maximum = 100_000_000, Increment = 5_000, ThousandsSeparator = true };
            txtTon = new TextBox { Location = new Point(545, 56), Size = new Size(100, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTrangThai = new TextBox { Location = new Point(745, 56), Size = new Size(215, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã VT", Location = new Point(16, 20), AutoSize = true }, txtMa,
                new Label { Text = "Tên vật tư", Location = new Point(175, 20), AutoSize = true }, txtTen,
                new Label { Text = "NCC", Location = new Point(570, 20), AutoSize = true }, cboNcc,
                new Label { Text = "ĐVT", Location = new Point(16, 60), AutoSize = true }, txtDVT,
                new Label { Text = "Giá nhập TT", Location = new Point(220, 60), AutoSize = true }, numGiaNhap,
                new Label { Text = "Tồn kho", Location = new Point(475, 60), AutoSize = true }, txtTon,
                new Label { Text = "Trạng thái", Location = new Point(665, 60), AutoSize = true }, txtTrangThai
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnKhoa = MakeBtn("Ngừng dùng", Color.FromArgb(230, 126, 34), 244, 120);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 378);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 492);

            btnThem.Click += (_, _) => { using var f = new FrmThemVatTu(_bus); if (f.ShowDialog(this) == DialogResult.OK) ShowData(_bus.Search(txtSearch.Text)); };
            btnSua.Click += BtnSua_Click;
            btnKhoa.Click += BtnKhoa_Click;
            btnXoa.Click += BtnXoa_Click;
            btnMoi.Click += (_, _) => ClearForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnKhoa, btnXoa, btnMoi });
            Controls.Add(dgv); Controls.Add(pnlInput); Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w = 104)
        {
            var b = new Button { Text = text, Location = new Point(x, 120), Size = new Size(w, 36), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData()
        {
            _bus.LoadData();
            cboNcc.DataSource = _bus.GetNhaCungCap();
            cboNcc.DisplayMember = nameof(NhaCungCapDto.TenNCC);
            cboNcc.ValueMember = nameof(NhaCungCapDto.MaNCC);
            ShowData(_bus.GetAll());
            ClearForm();
        }

        private void ShowData(List<VatTuDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} vật tư)";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtTen.Clear(); txtDVT.Clear();
            numGiaNhap.Value = 0; txtTon.Text = "0";
            txtTrangThai.Text = "DANG_SU_DUNG"; btnKhoa.Enabled = false;
            if (cboNcc.Items.Count > 0) cboNcc.SelectedIndex = 0;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn vật tư để sửa."); return; }
            var vt = new VatTuDto
            {
                MaVT = int.Parse(txtMa.Text),
                TenVT = txtTen.Text,
                MaNCC = cboNcc.SelectedValue is int ncc ? ncc : 0,
                DonViTinh = txtDVT.Text,
                DonGiaNhapThoaThuan = numGiaNhap.Value
            };
            string err = _bus.Update(vt);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not VatTuDto vt) return;
            string next = vt.TrangThai == "DANG_SU_DUNG" ? "NGUNG_SU_DUNG" : "DANG_SU_DUNG";
            string err = _bus.ChangeStatus(vt.MaVT, vt.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa vật tư \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
