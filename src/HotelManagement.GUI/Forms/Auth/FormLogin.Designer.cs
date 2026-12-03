namespace HotelManagement.GUI.Forms.Auth
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBrand = new Panel();
            pnlGoldBar = new Panel();
            lblBrandLogo = new Label();
            lblBrandName = new Label();
            lblBrandTagline = new Label();
            lblBrandFeatures = new Label();
            pnlRight = new Panel();
            lblLoginHeader = new Label();
            lblLoginSub = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblError = new Label();
            btnLogin = new Button();
            btnExit = new Button();
            pnlMockAccounts = new Panel();
            lblQuickFill = new Label();
            btnQuickAdmin = new Button();
            btnQuickQuanly = new Button();
            btnQuickLetan = new Button();
            btnQuickKho = new Button();
            pnlBrand.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlMockAccounts.SuspendLayout();
            SuspendLayout();

            // Left Hospitality Brand Panel
            pnlBrand.BackColor = Color.FromArgb(28, 37, 48);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Size = new Size(300, 520);
            pnlBrand.Controls.Add(pnlGoldBar);
            pnlBrand.Controls.Add(lblBrandLogo);
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Controls.Add(lblBrandTagline);
            pnlBrand.Controls.Add(lblBrandFeatures);

            pnlGoldBar.BackColor = Color.FromArgb(201, 158, 70);
            pnlGoldBar.Dock = DockStyle.Right;
            pnlGoldBar.Size = new Size(4, 520);

            lblBrandLogo.Font = new Font("Segoe UI Emoji", 38F);
            lblBrandLogo.ForeColor = Color.FromArgb(201, 158, 70);
            lblBrandLogo.Location = new Point(24, 56);
            lblBrandLogo.Size = new Size(248, 72);
            lblBrandLogo.Text = "🏨";
            lblBrandLogo.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(18, 138);
            lblBrandName.Size = new Size(260, 58);
            lblBrandName.Text = "GRAND HORIZON\nHOTEL PMS";
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandTagline.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblBrandTagline.ForeColor = Color.FromArgb(201, 158, 70);
            lblBrandTagline.Location = new Point(20, 206);
            lblBrandTagline.Size = new Size(256, 40);
            lblBrandTagline.Text = "Quản lý lưu trú, đặt phòng & dịch vụ chuyên nghiệp";
            lblBrandTagline.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandFeatures.Font = new Font("Segoe UI", 9F);
            lblBrandFeatures.ForeColor = Color.FromArgb(203, 213, 225);
            lblBrandFeatures.Location = new Point(28, 275);
            lblBrandFeatures.Size = new Size(244, 170);
            lblBrandFeatures.Text =
                "✦  Điều hành buồng phòng & check-in\n\n" +
                "✦  Hóa đơn lưu trú & dịch vụ minh bạch\n\n" +
                "✦  Quản lý vật tư & khuyến mãi linh hoạt\n\n" +
                "✦  Báo cáo doanh thu theo quý / năm";

            // Right Login Area
            pnlRight.BackColor = Color.White;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Padding = new Padding(36, 28, 36, 24);
            pnlRight.Controls.Add(lblLoginHeader);
            pnlRight.Controls.Add(lblLoginSub);
            pnlRight.Controls.Add(lblUsername);
            pnlRight.Controls.Add(txtUsername);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(chkShowPassword);
            pnlRight.Controls.Add(lblError);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(btnExit);
            pnlRight.Controls.Add(pnlMockAccounts);

            lblLoginHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLoginHeader.ForeColor = Color.FromArgb(28, 37, 48);
            lblLoginHeader.Location = new Point(36, 30);
            lblLoginHeader.AutoSize = true;
            lblLoginHeader.Text = "ĐĂNG NHẬP HỆ THỐNG";

            lblLoginSub.Font = new Font("Segoe UI", 9.25F);
            lblLoginSub.ForeColor = Color.FromArgb(107, 114, 128);
            lblLoginSub.Location = new Point(36, 65);
            lblLoginSub.Size = new Size(430, 22);
            lblLoginSub.Text = "Sử dụng tài khoản nhân viên để truy cập phân hệ làm việc";

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(31, 41, 55);
            lblUsername.Location = new Point(36, 112);
            lblUsername.Text = "Tên đăng nhập";

            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(36, 137);
            txtUsername.Size = new Size(428, 27);
            txtUsername.KeyDown += Input_KeyDown;

            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(31, 41, 55);
            lblPassword.Location = new Point(36, 182);
            lblPassword.Text = "Mật khẩu";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(36, 207);
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(428, 27);
            txtPassword.KeyDown += Input_KeyDown;

            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(75, 85, 99);
            chkShowPassword.Location = new Point(36, 245);
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 53, 69);
            lblError.Location = new Point(36, 274);
            lblError.Size = new Size(428, 22);
            lblError.Visible = false;

            btnLogin.BackColor = Color.FromArgb(15, 118, 110);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(36, 306);
            btnLogin.Size = new Size(300, 44);
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;

            btnExit.BackColor = Color.FromArgb(243, 244, 246);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(55, 65, 81);
            btnExit.Location = new Point(348, 306);
            btnExit.Size = new Size(116, 44);
            btnExit.Text = "THOÁT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += BtnExit_Click;

            pnlMockAccounts.BackColor = Color.FromArgb(249, 248, 245);
            pnlMockAccounts.BorderStyle = BorderStyle.FixedSingle;
            pnlMockAccounts.Location = new Point(36, 376);
            pnlMockAccounts.Size = new Size(428, 82);
            pnlMockAccounts.Controls.AddRange(new Control[] { lblQuickFill, btnQuickAdmin, btnQuickQuanly, btnQuickLetan, btnQuickKho });

            lblQuickFill.AutoSize = true;
            lblQuickFill.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblQuickFill.ForeColor = Color.FromArgb(75, 85, 99);
            lblQuickFill.Location = new Point(10, 8);
            lblQuickFill.Text = "Điền nhanh tài khoản mẫu (Mật khẩu: 123456):";

            btnQuickAdmin.Location = new Point(10, 34); btnQuickAdmin.Size = new Size(96, 34); btnQuickAdmin.Text = "Admin";
            btnQuickQuanly.Location = new Point(113, 34); btnQuickQuanly.Size = new Size(96, 34); btnQuickQuanly.Text = "Quản lý";
            btnQuickLetan.Location = new Point(216, 34); btnQuickLetan.Size = new Size(96, 34); btnQuickLetan.Text = "Lễ tân";
            btnQuickKho.Location = new Point(319, 34); btnQuickKho.Size = new Size(96, 34); btnQuickKho.Text = "Kho VT";

            foreach (var b in new[] { btnQuickAdmin, btnQuickQuanly, btnQuickLetan, btnQuickKho })
            {
                b.BackColor = Color.White;
                b.Cursor = Cursors.Hand;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
                b.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                b.ForeColor = Color.FromArgb(31, 41, 55);
                b.UseVisualStyleBackColor = false;
            }
            btnQuickAdmin.Click += BtnQuickAdmin_Click;
            btnQuickQuanly.Click += BtnQuickQuanly_Click;
            btnQuickLetan.Click += BtnQuickLetan_Click;
            btnQuickKho.Click += BtnQuickKho_Click;

            ClientSize = new Size(800, 500);
            Controls.Add(pnlRight);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Grand Horizon Hotel PMS - Đăng Nhập";
            pnlBrand.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlMockAccounts.ResumeLayout(false);
            pnlMockAccounts.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlBrand = null!, pnlGoldBar = null!, pnlRight = null!, pnlMockAccounts = null!;
        private Label lblBrandLogo = null!, lblBrandName = null!, lblBrandTagline = null!, lblBrandFeatures = null!;
        private Label lblLoginHeader = null!, lblLoginSub = null!, lblUsername = null!, lblPassword = null!, lblError = null!, lblQuickFill = null!;
        private TextBox txtUsername = null!, txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!, btnExit = null!, btnQuickAdmin = null!, btnQuickQuanly = null!, btnQuickLetan = null!, btnQuickKho = null!;
    }
}
