using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmLoaiPhong : Form
    {
        private readonly LoaiPhongBUS _bus = new();
        private TextBox txtSearch = null!, txtMa = null!, txtTen = null!, txtMoTa = null!, txtTrangThai = null!;
        private NumericUpDown numGiaDem = null!, numGiaGio = null!, numSoNguoi = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnKhoa = null!;

        public FrmLoaiPhong()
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
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ LOẠI PHÒNG", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Mã, tên loại phòng, mô tả..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 loại phòng)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "LoaiPhong", "DanhSach_LoaiPhong",
                () => ExcelImportCatalog.ForLoaiPhong(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaLoaiPhong", HeaderText = "Mã", Width = 60 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenLoaiPhong", HeaderText = "Tên loại phòng", Width = 180 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoDem", HeaderText = "Giá / đêm", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoGio", HeaderText = "Giá / giờ", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoNguoiToiDa", HeaderText = "Số người", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 130 },
                new DataGridViewTextBoxColumn { DataPropertyName = "MoTa", HeaderText = "Mô tả", Width = 260 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not LoaiPhongDto lp) return;
                txtMa.Text = lp.MaLoaiPhong.ToString();
                txtTen.Text = lp.TenLoaiPhong;
                numGiaDem.Value = lp.GiaTheoDem;
                numGiaGio.Value = lp.GiaTheoGio;
                numSoNguoi.Value = Math.Clamp(lp.SoNguoiToiDa, 1, 20);
                txtMoTa.Text = lp.MoTa ?? "";
                txtTrangThai.Text = lp.TrangThai;
                btnKhoa.Text = lp.TrangThai == "HOAT_DONG" ? "Ngừng HĐ" : "Kích hoạt";
                btnKhoa.Enabled = true;
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 190, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(105, 14), Size = new Size(90, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtTen = new TextBox { Location = new Point(315, 14), Size = new Size(210, 26) };
            numSoNguoi = new NumericUpDown { Location = new Point(645, 14), Size = new Size(80, 26), Minimum = 1, Maximum = 20, Value = 2 };
            txtTrangThai = new TextBox { Location = new Point(845, 14), Size = new Size(165, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            numGiaDem = new NumericUpDown { Location = new Point(105, 54), Size = new Size(150, 26), Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
            numGiaGio = new NumericUpDown { Location = new Point(355, 54), Size = new Size(150, 26), Maximum = 50_000_000, Increment = 20_000, ThousandsSeparator = true };
            txtMoTa = new TextBox { Location = new Point(585, 54), Size = new Size(425, 26) };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã loại", Location = new Point(16, 18), AutoSize = true }, txtMa,
                new Label { Text = "Tên loại phòng", Location = new Point(210, 18), AutoSize = true }, txtTen,
                new Label { Text = "Số người tối đa", Location = new Point(540, 18), AutoSize = true }, numSoNguoi,
                new Label { Text = "Trạng thái", Location = new Point(760, 18), AutoSize = true }, txtTrangThai,
                new Label { Text = "Giá đêm (đ)", Location = new Point(16, 58), AutoSize = true }, numGiaDem,
                new Label { Text = "Giá giờ (đ)", Location = new Point(275, 58), AutoSize = true }, numGiaGio,
                new Label { Text = "Mô tả", Location = new Point(525, 58), AutoSize = true }, txtMoTa
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnKhoa = MakeBtn("Ngừng HĐ", Color.FromArgb(230, 126, 34), 244, 120);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 378);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 492);

            btnThem.Click += (_, _) => { using var f = new FrmThemLoaiPhong(_bus); if (f.ShowDialog(this) == DialogResult.OK) ShowData(_bus.Search(txtSearch.Text)); };
            btnSua.Click += BtnSua_Click;
            btnKhoa.Click += BtnKhoa_Click;
            btnXoa.Click += BtnXoa_Click;
            btnMoi.Click += (_, _) => ClearForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnKhoa, btnXoa, btnMoi });
            Controls.Add(dgv); Controls.Add(pnlInput); Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w = 104)
        {
            var b = new Button { Text = text, Location = new Point(x, 122), Size = new Size(w, 36), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData() { _bus.LoadData(); ShowData(_bus.GetAll()); ClearForm(); }

        private void ShowData(List<LoaiPhongDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} loại phòng)";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtTen.Clear(); txtMoTa.Clear();
            numGiaDem.Value = 0; numGiaGio.Value = 0; numSoNguoi.Value = 2;
            txtTrangThai.Text = "HOAT_DONG"; btnKhoa.Enabled = false;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn một loại phòng để sửa."); return; }
            var lp = new LoaiPhongDto
            {
                MaLoaiPhong = int.Parse(txtMa.Text),
                TenLoaiPhong = txtTen.Text,
                GiaTheoDem = numGiaDem.Value,
                GiaTheoGio = numGiaGio.Value,
                SoNguoiToiDa = (int)numSoNguoi.Value,
                MoTa = txtMoTa.Text
            };
            string err = _bus.Update(lp);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not LoaiPhongDto lp) return;
            string next = lp.TrangThai == "HOAT_DONG" ? "NGUNG_HOAT_DONG" : "HOAT_DONG";
            string err = _bus.ChangeStatus(lp.MaLoaiPhong, lp.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa loại phòng \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
