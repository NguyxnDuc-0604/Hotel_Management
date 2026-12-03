using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagement.GUI.Helper
{
    internal static class AddDialogHelper
    {
        public static Form CreateModalForm(string title, int width, int height) => new()
        {
            Text = title,
            Size = new Size(width, height),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.FromArgb(236, 240, 241),
            Font = new Font("Segoe UI", 10F)
        };

        public static Panel CreateBodyPanel() => new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18),
            AutoScroll = true
        };

        public static void AddField(Control parent, string label, bool required, int y, Control input,
            int labelWidth = 155, int inputX = 180, int inputWidth = 280)
        {
            var lbl = new Label
            {
                AutoSize = true,
                Location = new Point(18, y + 4),
                MaximumSize = new Size(labelWidth, 0),
                Text = required ? $"{label} *" : label,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            input.Location = new Point(inputX, y);
            input.Width = inputWidth;
            if (!required && input is TextBox tb && string.IsNullOrEmpty(tb.PlaceholderText))
            {
                tb.PlaceholderText = "Không bắt buộc...";
            }
            parent.Controls.Add(lbl);
            parent.Controls.Add(input);
        }

        public static void AddFooter(Form dlg, Action onSave, string saveText = "Thêm")
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(14, 10, 14, 10)
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Size = new Size(95, 34),
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            var spacer = new Panel { Dock = DockStyle.Right, Width = 10 };

            var btnSave = new Button
            {
                Text = saveText,
                Size = new Size(120, 34),
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(26, 188, 156),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (_, _) => onSave();

            pnl.Controls.Add(btnSave);
            pnl.Controls.Add(spacer);
            pnl.Controls.Add(btnCancel);

            dlg.Controls.Add(pnl);
            dlg.CancelButton = btnCancel;
            dlg.AcceptButton = btnSave;
        }

        public static void DigitsOnly(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
