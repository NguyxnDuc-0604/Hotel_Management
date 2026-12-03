using HotelManagement.BUS;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.LeTan
{
    public class FrmTraCuuPhong : Form
    {
        private readonly TraCuuPhongBUS _bus = new();
        private TextBox txtSearch = null!;
        private ComboBox cboTrangThai = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;

        public FrmTraCuuPhong()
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
            var lblTitle = UiTheme.CreatePageTitle("TRA CỨU PHÒNG & BẢNG GIÁ HIỆN HÀNH", 14, 16);

            var pnlTools = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0)
            };
            txtSearch = new TextBox { Width = 250, Margin = new Padding(0, 1, 8, 0), PlaceholderText = "Số phòng, tầng, loại phòng..." };
            txtSearch.TextChanged += (_, _) => RefreshGrid();

            cboTrangThai = new ComboBox { Width = 155, Margin = new Padding(0, 1, 8, 0), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "TAT_CA", "TRONG", "DA_DAT", "DANG_THUE", "BAO_TRI", "NGUNG_HOAT_DONG" });
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += (_, _) => RefreshGrid();

            var btnRefresh = new Button { Text = "Tải lại", Size = new Size(85, 29), Margin = new Padding(0, 0, 10, 0), BackColor = UiTheme.EmeraldPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (_, _) => LoadData();

            lblCount = new Label { Text = "(0 phòng)", AutoSize = true, Margin = new Padding(0, 5, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, cboTrangThai, btnRefresh, lblCount });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "SoPhong", HeaderText = "Số phòng", Width = 85 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Tang", HeaderText = "Tầng", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenLoaiPhong", HeaderText = "Loại phòng", Width = 155 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoNguoiToiDa", HeaderText = "Tối đa", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoDem", HeaderText = "Giá niêm yết", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "PhanTramGiam", HeaderText = "% KM", Width = 70, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaHienTai", HeaderText = "Giá sau KM", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTheoGio", HeaderText = "Giá giờ", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 130 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenCTKM", HeaderText = "Khuyến mãi áp dụng", Width = 180 }
            );

            Controls.Add(dgv);
            Controls.Add(pnlTop);
        }

        private void LoadData() { _bus.LoadData(); RefreshGrid(); }

        private void RefreshGrid()
        {
            var list = _bus.Search(txtSearch.Text, cboTrangThai.SelectedItem?.ToString());
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} phòng)";
        }
    }
}
