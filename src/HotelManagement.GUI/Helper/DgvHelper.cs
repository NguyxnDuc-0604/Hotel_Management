using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement.GUI.Helper
{
    public static class DgvHelper
    {
        public static void Format(DataGridView dgv, bool readOnly = true)
        {
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = readOnly;
            dgv.MultiSelect = false;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(234, 236, 240);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Header tinh tế, không đổi màu xanh chói khi click vào cột
            Color headerBack = Color.FromArgb(41, 52, 66);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Dòng dữ liệu sạch sẽ, dịu mắt (không tô màu chói)
            Color selectBack = Color.FromArgb(232, 239, 247);
            Color selectFore = Color.FromArgb(17, 24, 39);

            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = selectBack;
            dgv.DefaultCellStyle.SelectionForeColor = selectFore;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectBack;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = selectFore;
        }

        public static void FormatListView(ListView lv)
        {
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = true;
            lv.MultiSelect = false;
            lv.HideSelection = false;
            lv.BorderStyle = BorderStyle.FixedSingle;
            lv.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lv.BackColor = Color.White;
            lv.ForeColor = Color.FromArgb(31, 41, 55);
        }
    }
}
