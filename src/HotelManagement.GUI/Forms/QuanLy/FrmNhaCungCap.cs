using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmNhaCungCap : Form
    {
        private readonly NhaCungCapBUS _bus = new();
        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtSDT = null!, txtEmail = null!, txtDiaChi = null!, txtTrangThai = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnKhoa = null!;

        public FrmNhaCungCap()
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
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ NHÀ CUNG CẤP VẬT TƯ", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã, tên NCC, SĐT, email, địa chỉ..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 NCC)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "NhaCungCap", "DanhSach_NhaCungCap",
                () => ExcelImportCatalog.ForNhaCungCap(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaNCC", HeaderText = "Mã NCC", Width = 75 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNCC", HeaderText = "Tên nhà cung cấp", Width = 280 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "SĐT", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Width = 190 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiaChi", HeaderText = "Địa chỉ", Width = 230 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 140 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not NhaCungCapDto n) return;
                txtMa.Text = n.MaNCC.ToString();
                txtTen.Text = n.TenNCC;
                txtSDT.Text = n.SoDienThoai ?? "";
                txtEmail.Text = n.Email ?? "";
                txtDiaChi.Text = n.DiaChi ?? "";
                txtTrangThai.Text = n.TrangThai;
                btnKhoa.Text = n.TrangThai == "DANG_HOP_TAC" ? "Ngừng HT" : "Hợp tác lại";
                btnKhoa.Enabled = true;
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 185, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(85, 16), Size = new Size(85, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(255, 16), Size = new Size(340, 26) };
            txtSDT = new TextBox { Location = new Point(675, 16), Size = new Size(140, 26), MaxLength = 11 };
            txtSDT.KeyPress += AddDialogHelper.DigitsOnly;
            txtTrangThai = new TextBox { Location = new Point(915, 16), Size = new Size(155, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            txtEmail = new TextBox { Location = new Point(85, 56), Size = new Size(270, 26) };
            txtDiaChi = new TextBox { Location = new Point(435, 56), Size = new Size(635, 26) };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã NCC", Location = new Point(16, 20), AutoSize = true }, txtMa,
                new Label { Text = "Tên NCC", Location = new Point(185, 20), AutoSize = true }, txtTen,
                new Label { Text = "SĐT", Location = new Point(620, 20), AutoSize = true }, txtSDT,
                new Label { Text = "Trạng thái", Location = new Point(835, 20), AutoSize = true }, txtTrangThai,
                new Label { Text = "Email", Location = new Point(16, 60), AutoSize = true }, txtEmail,
                new Label { Text = "Địa chỉ", Location = new Point(375, 60), AutoSize = true }, txtDiaChi
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnKhoa = MakeBtn("Ngừng HT", Color.FromArgb(230, 126, 34), 244, 120);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 378);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 492);

            btnThem.Click += (_, _) => { using var f = new FrmThemNhaCungCap(_bus); if (f.ShowDialog(this) == DialogResult.OK) ShowData(_bus.Search(txtSearch.Text)); };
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

        private void LoadData() { _bus.LoadData(); ShowData(_bus.GetAll()); ClearForm(); }

        private void ShowData(List<NhaCungCapDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} NCC)";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtTen.Clear(); txtSDT.Clear(); txtEmail.Clear(); txtDiaChi.Clear();
            txtTrangThai.Text = "DANG_HOP_TAC"; btnKhoa.Enabled = false;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn nhà cung cấp để sửa."); return; }
            var ncc = new NhaCungCapDto
            {
                MaNCC = int.Parse(txtMa.Text),
                TenNCC = txtTen.Text,
                SoDienThoai = txtSDT.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text
            };
            string err = _bus.Update(ncc);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not NhaCungCapDto n) return;
            string next = n.TrangThai == "DANG_HOP_TAC" ? "NGUNG_HOP_TAC" : "DANG_HOP_TAC";
            string err = _bus.ChangeStatus(n.MaNCC, n.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa NCC \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
