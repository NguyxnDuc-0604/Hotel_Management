using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmDichVu : Form
    {
        private readonly DichVuBUS _bus = new();
        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtDVT = null!, txtTrangThai = null!;
        private ComboBox cboLoai = null!;
        private NumericUpDown numGia = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnKhoa = null!;

        public FrmDichVu()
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
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ DỊCH VỤ & MINIBAR", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã, tên dịch vụ, loại..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 dịch vụ)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "DichVu", "DanhSach_DichVu",
                () => ExcelImportCatalog.ForDichVu(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaDV", HeaderText = "Mã DV", Width = 70 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ / Minibar", Width = 300 },
                new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Phân loại", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonViTinh", HeaderText = "ĐVT", Width = 95 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá", Width = 135, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 160 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not DichVuDto dv) return;
                txtMa.Text = dv.MaDV.ToString();
                txtTen.Text = dv.TenDV;
                cboLoai.SelectedItem = dv.LoaiDV;
                txtDVT.Text = dv.DonViTinh;
                numGia.Value = dv.DonGia;
                txtTrangThai.Text = dv.TrangThai;
                btnKhoa.Text = dv.TrangThai == "DANG_KINH_DOANH" ? "Ngừng KD" : "Mở lại";
                btnKhoa.Enabled = true;
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 185, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(85, 16), Size = new Size(85, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(265, 16), Size = new Size(320, 26) };
            cboLoai = new ComboBox { Location = new Point(680, 16), Size = new Size(140, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoai.Items.AddRange(new object[] { "DICH_VU", "MINIBAR" });
            txtDVT = new TextBox { Location = new Point(85, 56), Size = new Size(140, 26) };
            numGia = new NumericUpDown { Location = new Point(315, 56), Size = new Size(160, 26), Maximum = 100_000_000, Increment = 10_000, ThousandsSeparator = true };
            txtTrangThai = new TextBox { Location = new Point(580, 56), Size = new Size(180, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã DV", Location = new Point(16, 20), AutoSize = true }, txtMa,
                new Label { Text = "Tên dịch vụ", Location = new Point(185, 20), AutoSize = true }, txtTen,
                new Label { Text = "Phân loại", Location = new Point(605, 20), AutoSize = true }, cboLoai,
                new Label { Text = "ĐVT", Location = new Point(16, 60), AutoSize = true }, txtDVT,
                new Label { Text = "Đơn giá (đ)", Location = new Point(235, 60), AutoSize = true }, numGia,
                new Label { Text = "Trạng thái", Location = new Point(495, 60), AutoSize = true }, txtTrangThai
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnKhoa = MakeBtn("Ngừng KD", Color.FromArgb(230, 126, 34), 244, 120);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 378);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 492);

            btnThem.Click += (_, _) => { using var f = new FrmThemDichVu(_bus); if (f.ShowDialog(this) == DialogResult.OK) ShowData(_bus.Search(txtSearch.Text)); };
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

        private void ShowData(List<DichVuDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} dịch vụ)";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtTen.Clear(); txtDVT.Clear();
            cboLoai.SelectedIndex = 0; numGia.Value = 0;
            txtTrangThai.Text = "DANG_KINH_DOANH"; btnKhoa.Enabled = false;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn dịch vụ để sửa."); return; }
            var dv = new DichVuDto
            {
                MaDV = int.Parse(txtMa.Text),
                TenDV = txtTen.Text,
                LoaiDV = cboLoai.SelectedItem?.ToString() ?? "DICH_VU",
                DonViTinh = txtDVT.Text,
                DonGia = numGia.Value
            };
            string err = _bus.Update(dv);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not DichVuDto dv) return;
            string next = dv.TrangThai == "DANG_KINH_DOANH" ? "NGUNG_KINH_DOANH" : "DANG_KINH_DOANH";
            string err = _bus.ChangeStatus(dv.MaDV, dv.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa dịch vụ \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
