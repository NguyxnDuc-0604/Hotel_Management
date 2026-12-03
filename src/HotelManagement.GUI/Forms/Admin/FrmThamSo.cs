using HotelManagement.BUS;
using HotelManagement.Dtos;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms.Admin
{
    public class FrmThamSo : Form
    {
        private readonly ThamSoBUS _bus = new();
        private DataGridView dgv = null!;
        private TextBox txtTen = null!, txtMoTa = null!;
        private NumericUpDown numGiaTri = null!;

        public FrmThamSo()
        {
            InitializeUI();
            DgvHelper.Format(dgv);
            Load += (_, _) => LoadData();
        }

        private void InitializeUI()
        {
            BackColor = UiTheme.WarmCanvas;
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White };
            var lblTitle = UiTheme.CreatePageTitle("BẢNG THAM SỐ HỆ THỐNG KHÁCH SẠN", 16, 16);
            pnlTop.Controls.Add(lblTitle);

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "TenThamSo", HeaderText = "Tên tham số", Width = 220 },
                new DataGridViewTextBoxColumn { DataPropertyName = "GiaTri", HeaderText = "Giá trị", Width = 160, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
                new DataGridViewTextBoxColumn { DataPropertyName = "MoTa", HeaderText = "Mô tả", Width = 450 }
            );
            dgv.SelectionChanged += (_, _) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is not ThamSoDto t) return;
                txtTen.Text = t.TenThamSo;
                numGiaTri.Value = Math.Min(numGiaTri.Maximum, Math.Max(numGiaTri.Minimum, t.GiaTri));
                txtMoTa.Text = t.MoTa ?? "";
            };

            var pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 150, BackColor = Color.White, Padding = new Padding(16) };
            txtTen = new TextBox { Location = new Point(130, 20), Size = new Size(240, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };
            numGiaTri = new NumericUpDown { Location = new Point(490, 20), Size = new Size(180, 26), DecimalPlaces = 2, Maximum = 100_000_000, ThousandsSeparator = true };
            txtMoTa = new TextBox { Location = new Point(130, 62), Size = new Size(540, 26), ReadOnly = true, BackColor = Color.FromArgb(236, 240, 241), TabStop = false };

            var btnLuu = new Button
            {
                Text = "Lưu thay đổi",
                Location = new Point(700, 18),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtTen.Text))
                {
                    MessageBox.Show("Hãy chọn một tham số trên bảng để cập nhật.");
                    return;
                }
                string err = _bus.Update(txtTen.Text, numGiaTri.Value);
                if (!string.IsNullOrEmpty(err))
                {
                    MessageBox.Show(err, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật tham số thành công.");
                ShowData();
            };

            pnlInput.Controls.AddRange(new Control[]
            {
                new Label { Text = "Tên tham số", Location = new Point(16, 24), AutoSize = true }, txtTen,
                new Label { Text = "Giá trị", Location = new Point(410, 24), AutoSize = true }, numGiaTri,
                new Label { Text = "Mô tả", Location = new Point(16, 66), AutoSize = true }, txtMoTa,
                btnLuu
            });

            Controls.Add(dgv);
            Controls.Add(pnlInput);
            Controls.Add(pnlTop);
        }

        private void LoadData()
        {
            _bus.LoadData();
            ShowData();
        }

        private void ShowData()
        {
            dgv.DataSource = null;
            dgv.DataSource = _bus.GetAll().ToList();
        }
    }
}
