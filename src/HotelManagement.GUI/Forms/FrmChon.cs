using System.Collections;
using HotelManagement.GUI.Helper;

namespace HotelManagement.GUI.Forms
{
    public class FrmChon : Form
    {
        private readonly Func<string, IList> _search;
        private readonly string _keyProp;
        private TextBox txtSearch = null!;
        private DataGridView dgv = null!;

        public FrmChon(string title, Func<string, IList> search,
                       (string Header, string Prop, string? Fmt)[] cols, string keyProp)
        {
            _search = search;
            _keyProp = keyProp;
            InitializeUI(title, cols);
            Load += (_, _) => { ShowData(); txtSearch.Focus(); };
        }

        private void InitializeUI(string title, (string Header, string Prop, string? Fmt)[] cols)
        {
            Text = title;
            Size = new Size(760, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White, Padding = new Padding(12) };
            var lbl = new Label { Text = "Tìm kiếm:", AutoSize = true, Location = new Point(14, 17) };
            txtSearch = new TextBox { Location = new Point(92, 13), Size = new Size(635, 26), PlaceholderText = "Nhập từ khóa tìm kiếm..." };
            txtSearch.TextChanged += (_, _) => ShowData();
            pnlTop.Controls.AddRange(new Control[] { lbl, txtSearch });

            dgv = new DataGridView { Dock = DockStyle.Fill };
            DgvHelper.Format(dgv);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (var c in cols)
            {
                var col = new DataGridViewTextBoxColumn { DataPropertyName = c.Prop, HeaderText = c.Header };
                if (c.Fmt != null)
                {
                    col.DefaultCellStyle.Format = c.Fmt;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgv.Columns.Add(col);
            }
            dgv.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ChonDong(); };
            dgv.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ChonDong(); } };

            var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(12, 10, 12, 10) };
            var btnHuy = new Button
            {
                Text = "Hủy",
                Size = new Size(95, 34),
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (_, _) => Close();

            var spacer = new Panel { Dock = DockStyle.Right, Width = 10 };

            var btnChon = new Button
            {
                Text = "Chọn",
                Size = new Size(110, 34),
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnChon.FlatAppearance.BorderSize = 0;
            btnChon.Click += (_, _) => ChonDong();

            pnlBot.Controls.AddRange(new Control[] { btnChon, spacer, btnHuy });

            Controls.Add(dgv);
            Controls.Add(pnlBot);
            Controls.Add(pnlTop);
        }

        private void ShowData()
        {
            dgv.DataSource = null;
            dgv.DataSource = _search(txtSearch.Text);
        }

        private void ChonDong()
        {
            var item = dgv.CurrentRow?.DataBoundItem;
            if (item == null)
            {
                MessageBox.Show("Hãy chọn một dòng.");
                return;
            }
            var prop = item.GetType().GetProperty(_keyProp);
            if (prop == null) return;

            ChonDuLieu.Ma = Convert.ToInt32(prop.GetValue(item));
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public static class ChonDuLieu
    {
        public static int? Ma { get; set; }
    }
}
