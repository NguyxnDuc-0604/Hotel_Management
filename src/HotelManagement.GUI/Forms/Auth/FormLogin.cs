using System;
using System.Drawing;
using System.Windows.Forms;
using HotelManagement.BUS;
using HotelManagement.GUI.Forms.Home;

namespace HotelManagement.GUI.Forms.Auth
{
    public partial class FormLogin : Form
    {
        private readonly AuthBUS _authBUS;

        public FormLogin()
        {
            InitializeComponent();
            _authBUS = new AuthBUS();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            lblError.Visible = false;
            lblError.Text = string.Empty;

            Cursor = Cursors.WaitCursor;
            try
            {
                var (success, message, user) = _authBUS.Login(username, password);

                if (!success || user == null)
                {
                    lblError.ForeColor = Color.FromArgb(220, 53, 69);
                    lblError.Text = $"❌ {message}";
                    lblError.Visible = true;
                    txtPassword.Focus();
                    return;
                }

                this.Hide();

                HomeForm homeForm = new HomeForm(user);
                homeForm.WindowState = FormWindowState.Maximized;
                homeForm.FormClosed += (s, args) =>
                {
                    _authBUS.Logout();
                    txtPassword.Clear();
                    lblError.Visible = false;
                    this.Show();
                    txtUsername.Focus();
                    txtUsername.SelectAll();
                };

                homeForm.Show();
            }
            catch (Exception ex)
            {
                lblError.ForeColor = Color.FromArgb(220, 53, 69);
                lblError.Text = $"❌ Lỗi ngoại lệ: {ex.Message}";
                lblError.Visible = true;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void Input_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnLogin_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát khỏi hệ thống?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void BtnQuickAdmin_Click(object? sender, EventArgs e)
        {
            txtUsername.Text = "admin";
            txtPassword.Text = "123456";
            lblError.Visible = false;
            txtPassword.Focus();
        }

        private void BtnQuickQuanly_Click(object? sender, EventArgs e)
        {
            txtUsername.Text = "quanly1";
            txtPassword.Text = "123456";
            lblError.Visible = false;
            txtPassword.Focus();
        }

        private void BtnQuickLetan_Click(object? sender, EventArgs e)
        {
            txtUsername.Text = "letan1";
            txtPassword.Text = "123456";
            lblError.Visible = false;
            txtPassword.Focus();
        }

        private void BtnQuickKho_Click(object? sender, EventArgs e)
        {
            txtUsername.Text = "kho1";
            txtPassword.Text = "123456";
            lblError.Visible = false;
            txtPassword.Focus();
        }
    }
}
