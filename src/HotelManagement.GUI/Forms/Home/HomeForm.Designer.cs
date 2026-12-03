namespace HotelManagement.GUI.Forms.Home
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            pnlGoldAccent = new Panel();
            lblTitle = new Label();
            pnlUserInfo = new Panel();
            lblRoleBadge = new Label();
            lblUserName = new Label();
            btnLogout = new Button();
            pnlSubHeader = new Panel();
            lblSubTitle = new Label();
            pnlMain = new Panel();
            flowTiles = new FlowLayoutPanel();
            pnlHeader.SuspendLayout();
            pnlUserInfo.SuspendLayout();
            pnlSubHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(28, 37, 48);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlUserInfo);
            pnlHeader.Controls.Add(pnlGoldAccent);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1184, 78);

            pnlGoldAccent.BackColor = Color.FromArgb(201, 158, 70);
            pnlGoldAccent.Dock = DockStyle.Bottom;
            pnlGoldAccent.Size = new Size(1184, 3);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(28, 21);
            lblTitle.Text = "🏨  GRAND HORIZON — HOTEL MANAGEMENT";
            lblTitle.UseMnemonic = false;

            pnlUserInfo.Controls.Add(lblRoleBadge);
            pnlUserInfo.Controls.Add(lblUserName);
            pnlUserInfo.Controls.Add(btnLogout);
            pnlUserInfo.Dock = DockStyle.Right;
            pnlUserInfo.Size = new Size(640, 75);

            lblRoleBadge.BackColor = Color.FromArgb(15, 118, 110);
            lblRoleBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.White;
            lblRoleBadge.Location = new Point(30, 20);
            lblRoleBadge.Size = new Size(185, 36);
            lblRoleBadge.TextAlign = ContentAlignment.MiddleCenter;

            lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(229, 231, 235);
            lblUserName.Location = new Point(225, 18);
            lblUserName.Size = new Size(285, 40);
            lblUserName.TextAlign = ContentAlignment.MiddleRight;

            btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(522, 20);
            btnLogout.Size = new Size(98, 36);
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;

            pnlSubHeader.BackColor = Color.White;
            pnlSubHeader.Controls.Add(lblSubTitle);
            pnlSubHeader.Dock = DockStyle.Top;
            pnlSubHeader.Size = new Size(1184, 48);

            lblSubTitle.Dock = DockStyle.Fill;
            lblSubTitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubTitle.ForeColor = Color.FromArgb(75, 85, 99);
            lblSubTitle.Padding = new Padding(32, 0, 0, 0);
            lblSubTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblSubTitle.UseMnemonic = false;

            pnlMain.BackColor = Color.FromArgb(245, 243, 238);
            pnlMain.Controls.Add(flowTiles);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(36, 28, 36, 28);

            flowTiles.AutoScroll = true;
            flowTiles.Dock = DockStyle.Fill;

            ClientSize = new Size(1184, 711);
            Controls.Add(pnlMain);
            Controls.Add(pnlSubHeader);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1000, 650);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Text = "Grand Horizon Hotel PMS - Bảng Điều Hành";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlUserInfo.ResumeLayout(false);
            pnlSubHeader.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!, pnlGoldAccent = null!, pnlUserInfo = null!, pnlSubHeader = null!, pnlMain = null!;
        private Label lblTitle = null!, lblRoleBadge = null!, lblUserName = null!, lblSubTitle = null!;
        private Button btnLogout = null!;
        private FlowLayoutPanel flowTiles = null!;
    }
}
