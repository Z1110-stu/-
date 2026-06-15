using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ChangchunMetroGIS.Models;
using ChangchunMetroGIS.Repositories;

namespace ChangchunMetroGIS.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly UserRepository _repository = new UserRepository();
        private List<UserRole> _roles = new List<UserRole>();

        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            FillSelected();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddUser();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateUser();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetPassword();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteUser();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadData()
        {
            _roles = _repository.GetRoles();
            cboRole.DataSource = _roles;
            cboRole.DisplayMember = "DisplayName";
            cboRole.ValueMember = "RoleId";
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            gridUsers.DataSource = null;
            gridUsers.DataSource = _repository.GetUsers();
        }

        private AppUser SelectedUser()
        {
            return gridUsers.CurrentRow == null ? null : gridUsers.CurrentRow.DataBoundItem as AppUser;
        }

        private void FillSelected()
        {
            var user = SelectedUser();
            if (user == null) return;
            txtUserName.Text = user.UserName;
            chkActive.Checked = user.IsActive;
            var role = _roles.FirstOrDefault(r => r.RoleId == user.RoleId);
            if (role != null) cboRole.SelectedItem = role;
        }

        private void AddUser()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(this, "新增用户需要填写用户名和初始密码。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var role = cboRole.SelectedItem as UserRole;
            if (role == null) return;
            _repository.AddUser(txtUserName.Text, txtPassword.Text, role.RoleId);
            txtPassword.Clear();
            RefreshGrid();
        }

        private void UpdateUser()
        {
            var user = SelectedUser();
            var role = cboRole.SelectedItem as UserRole;
            if (user == null || role == null) return;
            _repository.UpdateUser(user.UserId, role.RoleId, chkActive.Checked);
            RefreshGrid();
        }

        private void ResetPassword()
        {
            var user = SelectedUser();
            if (user == null) return;
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(this, "请在密码框输入新密码。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _repository.ResetPassword(user.UserId, txtPassword.Text);
            txtPassword.Clear();
            RefreshGrid();
        }

        private void DeleteUser()
        {
            var user = SelectedUser();
            if (user == null) return;
            if (MessageBox.Show(this, "确认删除用户“" + user.UserName + "”？admin 用户不会被删除。", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.DeleteUser(user.UserId);
                RefreshGrid();
            }
        }
    }
}
