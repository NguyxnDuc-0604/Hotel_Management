namespace HotelManagement.GUI.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            pnlGoldAccent = new Panel();
            lblAppTitle = new Label();
            pnlUserInfo = new Panel();
            lblRoleBadge = new Label();
            lblUserName = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            pnlMenuContainer = new Panel();
            pnlHomeAction = new Panel();
            btnReturnHome = new Button();
            pnlRoleHeader = new Panel();
            lblMenuHeader = new Label();
            pnlContent = new Panel();
            pnlWelcomeCard = new Panel();
            pnlTop.SuspendLayout();
            pnlUserInfo.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlHomeAction.SuspendLayout();
            pnlRoleHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();

            pnlTop.BackColor = Color.FromArgb(28, 37, 48);
            pnlTop.Controls.Add(lblAppTitle);
            pnlTop.Controls.Add(pnlUserInfo);
            pnlTop.Controls.Add(pnlGoldAccent);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Size = new Size(1184, 66);

            pnlGoldAccent.BackColor = Color.FromArgb(201, 158, 70);
            pnlGoldAccent.Dock = DockStyle.Bottom;
            pnlGoldAccent.Size = new Size(1184, 3);

            lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(22, 14);
            lblAppTitle.Size = new Size(370, 34);
            lblAppTitle.Text = "🏨  GRAND HORIZON PMS";
            lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblAppTitle.UseMnemonic = false;

            pnlUserInfo.Controls.Add(lblRoleBadge);
            pnlUserInfo.Controls.Add(lblUserName);
            pnlUserInfo.Controls.Add(btnLogout);
            pnlUserInfo.Dock = DockStyle.Right;
            pnlUserInfo.Size = new Size(624, 63);

            lblRoleBadge.BackColor = Color.FromArgb(15, 118, 110);
            lblRoleBadge.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.White;
            lblRoleBadge.Location = new Point(18, 15);
            lblRoleBadge.Size = new Size(185, 34);
            lblRoleBadge.TextAlign = ContentAlignment.MiddleCenter;

            lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(229, 231, 235);
            lblUserName.Location = new Point(214, 12);
            lblUserName.Size = new Size(286, 38);
            lblUserName.TextAlign = ContentAlignment.MiddleRight;

            btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(514, 15);
            btnLogout.Size = new Size(92, 34);
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;

            pnlSidebar.BackColor = Color.FromArgb(35, 45, 59);
            pnlSidebar.Controls.Add(pnlMenuContainer);
            pnlSidebar.Controls.Add(pnlHomeAction);
            pnlSidebar.Controls.Add(pnlRoleHeader);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Size = new Size(250, 569);

            pnlMenuContainer.AutoScroll = true;
            pnlMenuContainer.Dock = DockStyle.Fill;

            pnlHomeAction.BackColor = Color.FromArgb(35, 45, 59);
            pnlHomeAction.Controls.Add(btnReturnHome);
            pnlHomeAction.Dock = DockStyle.Top;
            pnlHomeAction.Padding = new Padding(10, 6, 10, 6);
            pnlHomeAction.Size = new Size(250, 48);

            btnReturnHome.BackColor = Color.FromArgb(180, 134, 45);
            btnReturnHome.Cursor = Cursors.Hand;
            btnReturnHome.Dock = DockStyle.Fill;
            btnReturnHome.FlatAppearance.BorderSize = 0;
            btnReturnHome.FlatStyle = FlatStyle.Flat;
            btnReturnHome.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReturnHome.ForeColor = Color.White;
            btnReturnHome.Text = "🏠  VỀ TRANG CHỦ";
            btnReturnHome.UseVisualStyleBackColor = false;
            btnReturnHome.Click += BtnReturnHome_Click;

            pnlRoleHeader.BackColor = Color.FromArgb(28, 37, 48);
            pnlRoleHeader.Controls.Add(lblMenuHeader);
            pnlRoleHeader.Dock = DockStyle.Top;
            pnlRoleHeader.Size = new Size(250, 44);

            lblMenuHeader.Dock = DockStyle.Fill;
            lblMenuHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMenuHeader.ForeColor = Color.FromArgb(201, 158, 70);
            lblMenuHeader.Text = "PHÂN HỆ NGHIỆP VỤ";
            lblMenuHeader.TextAlign = ContentAlignment.MiddleCenter;

            pnlContent.BackColor = Color.FromArgb(245, 243, 238);
            pnlContent.Controls.Add(pnlWelcomeCard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Padding = new Padding(10);

            pnlWelcomeCard.BackColor = Color.White;
            pnlWelcomeCard.Dock = DockStyle.Fill;
            pnlWelcomeCard.Padding = new Padding(26, 22, 26, 22);

            ClientSize = new Size(1184, 634);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTop);
            MinimumSize = new Size(1000, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Grand Horizon Hotel PMS";
            WindowState = FormWindowState.Maximized;
            pnlTop.ResumeLayout(false);
            pnlUserInfo.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlHomeAction.ResumeLayout(false);
            pnlRoleHeader.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlTop = null!, pnlGoldAccent = null!, pnlHomeAction = null!, pnlUserInfo = null!, pnlSidebar = null!, pnlRoleHeader = null!, pnlMenuContainer = null!, pnlContent = null!, pnlWelcomeCard = null!;
        private Label lblAppTitle = null!, lblUserName = null!, lblRoleBadge = null!, lblMenuHeader = null!;
        private Button btnReturnHome = null!, btnLogout = null!;
    }
}
