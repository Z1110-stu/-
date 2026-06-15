using System;
using System.Windows.Forms;
using ChangchunMetroGIS.Models;
using ChangchunMetroGIS.Services;

namespace ChangchunMetroGIS.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new AuthService();

        public SessionContext CurrentSession { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DoLogin();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) DoLogin();
        }

        private void DoLogin()
        {
            try
            {
                var user = _authService.Login(txtUserName.Text, txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show(this, "用户名或密码错误，或用户已被禁用。", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CurrentSession = new SessionContext(user);
                if (user.MustChangePassword)
                {
                    MessageBox.Show(this, "当前账号为初始密码，建议在用户管理中重置密码。", "安全提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "登录异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
