using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Forms.Dialogs;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.QuanLy
{
    public class FrmPhong : Form
    {
        private readonly PhongBUS _bus = new();
        private TextBox txtSearch = null!, txtMa = null!, txtSoPhong = null!, txtGhiChu = null!, txtTrangThai = null!;
        private NumericUpDown numTang = null!;
        private ComboBox cboLoai = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;
        private Button btnBaoTri = null!, btnNgung = null!;

        public FrmPhong()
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
            var lblTitle = UiTheme.CreatePageTitle("QUẢN LÝ PHÒNG KHÁCH SẠN", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Số phòng, tầng, loại phòng, trạng thái..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 phòng)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            ExcelImportCatalog.AttachImportExportButtons(
                pnlTools, txtSearch, this, () => dgv, "Phong", "DanhSach_Phong",
                () => ExcelImportCatalog.ForPhong(_bus),
                () => ShowData(_bus.Search(txtSearch.Text)));
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaPhong", HeaderText = "Mã", Width = 55 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoPhong", HeaderText = "Số phòng", Width = 95 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Tang", HeaderText = "Tầng", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenLoaiPhong", HeaderText = "Loại phòng", Width = 160 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoDem", HeaderText = "Giá / đêm", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoGio", HeaderText = "Giá / giờ", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoNguoiToiDa", HeaderText = "Tối đa", Width = 75, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 135 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú", Width = 210 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not PhongDto p) return;
                txtMa.Text = p.MaPhong.ToString();
                txtSoPhong.Text = p.SoPhong;
                numTang.Value = Math.Clamp(p.Tang, 1, 50);
                cboLoai.SelectedValue = p.MaLoaiPhong;
                txtTrangThai.Text = p.TrangThai;
                txtGhiChu.Text = p.GhiChu ?? "";
                btnBaoTri.Text = p.TrangThai == "BAO_TRI" ? "Mở lại (Trống)" : "Đưa vào bảo trì";
                btnNgung.Text = p.TrangThai == "NGUNG_HOAT_DONG" ? "Mở lại (Trống)" : "Ngừng hoạt động";
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 190, BackColor = Color.White, Padding = new Padding(12) };
            txtMa = new TextBox { Location = new Point(95, 14), Size = new Size(80, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtSoPhong = new TextBox { Location = new Point(265, 14), Size = new Size(120, 26) };
            numTang = new NumericUpDown { Location = new Point(455, 14), Size = new Size(70, 26), Minimum = 1, Maximum = 50, Value = 1 };
            cboLoai = new ComboBox { Location = new Point(635, 14), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            txtTrangThai = new TextBox { Location = new Point(935, 14), Size = new Size(140, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            txtGhiChu = new TextBox { Location = new Point(95, 54), Size = new Size(980, 26) };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Mã phòng", Location = new Point(16, 18), AutoSize = true }, txtMa,
                new Label { Text = "Số phòng", Location = new Point(195, 18), AutoSize = true }, txtSoPhong,
                new Label { Text = "Tầng", Location = new Point(405, 18), AutoSize = true }, numTang,
                new Label { Text = "Loại phòng", Location = new Point(545, 18), AutoSize = true }, cboLoai,
                new Label { Text = "Trạng thái", Location = new Point(850, 18), AutoSize = true }, txtTrangThai,
                new Label { Text = "Ghi chú", Location = new Point(16, 58), AutoSize = true }, txtGhiChu
            });

            var btnThem = MakeBtn("Thêm", Color.FromArgb(26, 188, 156), 16);
            var btnSua = MakeBtn("Cập nhật", Color.FromArgb(52, 152, 219), 130);
            btnBaoTri = MakeBtn("Đưa vào bảo trì", Color.FromArgb(230, 126, 34), 244, 145);
            btnNgung = MakeBtn("Ngừng hoạt động", Color.FromArgb(142, 68, 173), 403, 150);
            var btnXoa = MakeBtn("Xóa", Color.FromArgb(231, 76, 60), 567);
            var btnMoi = MakeBtn("Làm mới", Color.FromArgb(127, 140, 141), 681);

            btnThem.Click += (_, _) => { using var f = new FrmThemPhong(_bus); if (f.ShowDialog(this) == DialogResult.OK) ShowData(_bus.Search(txtSearch.Text)); };
            btnSua.Click += BtnSua_Click;
            btnBaoTri.Click += (_, _) => DoiTrangThai("BAO_TRI");
            btnNgung.Click += (_, _) => DoiTrangThai("NGUNG_HOAT_DONG");
            btnXoa.Click += BtnXoa_Click;
            btnMoi.Click += (_, _) => ClearForm();

            pnlInput.Controls.AddRange(new Control[] { btnThem, btnSua, btnBaoTri, btnNgung, btnXoa, btnMoi });
            Controls.Add(dgv); Controls.Add(pnlInput); Controls.Add(pnlTop);
        }

        private static Button MakeBtn(string text, Color c, int x, int w = 104)
        {
            var b = new Button { Text = text, Location = new Point(x, 122), Size = new Size(w, 36), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadData()
        {
            _bus.LoadData();
            cboLoai.DataSource = _bus.GetAllLoaiPhong();
            cboLoai.DisplayMember = nameof(LoaiPhongDto.TenLoaiPhong);
            cboLoai.ValueMember = nameof(LoaiPhongDto.MaLoaiPhong);
            ShowData(_bus.GetAll());
            ClearForm();
        }

        private void ShowData(List<PhongDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} phòng)";
        }

        private void ClearForm()
        {
            txtMa.Clear(); txtSoPhong.Clear(); txtGhiChu.Clear();
            numTang.Value = 1; txtTrangThai.Text = "TRONG";
            if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
            dgv.ClearSelection();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) { MessageBox.Show("Hãy chọn một phòng trên lưới để cập nhật."); return; }
            var p = new PhongDto
            {
                MaPhong = int.Parse(txtMa.Text),
                SoPhong = txtSoPhong.Text,
                Tang = (int)numTang.Value,
                MaLoaiPhong = cboLoai.SelectedValue is int lp ? lp : 0,
                GhiChu = txtGhiChu.Text
            };
            string err = _bus.Update(p);
            if (err != "") { MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            MessageBox.Show("Cập nhật phòng thành công.");
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void DoiTrangThai(string target)
        {
            if (dgv.CurrentRow?.DataBoundItem is not PhongDto p) return;
            string next = p.TrangThai == target ? "TRONG" : target;
            string err = _bus.ChangeStatus(p.MaPhong, p.TrangThai, next);
            if (err != "") { MessageBox.Show(err, "Không thể đổi trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text)) return;
            if (MessageBox.Show($"Xóa phòng {txtSoPhong.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string err = _bus.Delete(int.Parse(txtMa.Text));
            if (err != "") { MessageBox.Show(err, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ShowData(_bus.Search(txtSearch.Text));
            ClearForm();
        }
    }
}
