using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Kho
{
    public class FrmKiemTraTon : Form
    {
        private readonly VatTuBUS _bus = new();
        private TextBox txtSearch = null!;
        private ComboBox cboSapXep = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;

        public FrmKiemTraTon()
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
            var lblTitle = UiTheme.CreatePageTitle("KIỂM TRA TỒN KHO VẬT TƯ", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 3, 0, 0) };
            txtSearch = new TextBox { Width = 250, Margin = new Padding(0, 1, 8, 0), PlaceholderText = "Tìm mã, tên vật tư, NCC..." };
            txtSearch.TextChanged += (_, _) => RefreshGrid();
            cboSapXep = new ComboBox { Width = 175, Margin = new Padding(0, 1, 8, 0), DropDownStyle = ComboBoxStyle.DropDownList };
            cboSapXep.Items.AddRange(new object[] { "Mặc định", "Tồn tăng dần (Cảnh báo)", "Tồn giảm dần" });
            cboSapXep.SelectedIndex = 1;
            cboSapXep.SelectedIndexChanged += (_, _) => RefreshGrid();

            var btnMoi = new Button { Text = "Làm mới", Size = new Size(90, 29), Margin = new Padding(0, 0, 10, 0), BackColor = UiTheme.EmeraldPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnMoi.FlatAppearance.BorderSize = 0;
            btnMoi.Click += (_, _) => { txtSearch.Clear(); cboSapXep.SelectedIndex = 1; LoadData(); };
            lblCount = new Label { Text = "(0 vật tư)", AutoSize = true, Margin = new Padding(0, 5, 0, 0), ForeColor = UiTheme.MutedText };

            pnlTools.Controls.AddRange(new Control[] { txtSearch, cboSapXep, btnMoi, lblCount });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaVT", HeaderText = "Mã VT", Width = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenVT", HeaderText = "Tên vật tư", Width = 280 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNCC", HeaderText = "Nhà cung cấp", Width = 230 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DonViTinh", HeaderText = "ĐVT", Width = 80 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaNhap", HeaderText = "Giá nhập", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongTon", HeaderText = "Tồn kho", Width = 95, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 135 }
            );

            Controls.Add(dgv);
            Controls.Add(pnlTop);
        }

        private void LoadData() { _bus.LoadData(); RefreshGrid(); }

        private void RefreshGrid()
        {
            var list = _bus.Search(txtSearch.Text);
            list = cboSapXep.SelectedIndex switch
            {
                1 => list.OrderBy(x => x.SoLuongTon).ToList(),
                2 => list.OrderByDescending(x => x.SoLuongTon).ToList(),
                _ => list
            };
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} vật tư)";
        }
    }
}
