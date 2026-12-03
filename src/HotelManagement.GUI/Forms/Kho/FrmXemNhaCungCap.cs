using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Kho
{
    public class FrmXemNhaCungCap : Form
    {
        private readonly NhaCungCapBUS _bus = new();
        private TextBox txtSearch = null!;
        private DataGridView dgv = null!;
        private Label lblCount = null!;

        public FrmXemNhaCungCap()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            Load += (_, _) => { _bus.LoadData(); ShowData(_bus.GetAll()); };
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10) };
            var lblTitle = UiTheme.CreatePageTitle("TRA CỨU NHÀ CUNG CẤP VẬT TƯ", 14, 16);
            var pnlTools = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
            txtSearch = new TextBox { Width = 320, Margin = new Padding(0, 0, 10, 0), PlaceholderText = "Tìm mã, tên NCC, SĐT, địa chỉ..." };
            txtSearch.TextChanged += (_, _) => ShowData(_bus.Search(txtSearch.Text));
            lblCount = new Label { Text = "(0 NCC)", AutoSize = true, Margin = new Padding(0, 4, 0, 0), ForeColor = UiTheme.MutedText };
            pnlTools.Controls.AddRange(new Control[] { txtSearch, lblCount });
            pnlTop.Controls.AddRange(new Control[] { lblTitle, pnlTools });

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "MaNCC", HeaderText = "Mã NCC", Width = 75 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenNCC", HeaderText = "Tên nhà cung cấp", Width = 280 },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "SĐT", Width = 120 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Width = 190 },
                new DataGridViewTextBoxColumn { DataPropertyName = "DiaChi", HeaderText = "Địa chỉ", Width = 240 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 140 }
            );

            Controls.Add(dgv);
            Controls.Add(pnlTop);
        }

        private void ShowData(List<NhaCungCapDto> list)
        {
            dgv.DataSource = null;
            dgv.DataSource = list;
            lblCount.Text = $"({list.Count} NCC)";
        }
    }
}
