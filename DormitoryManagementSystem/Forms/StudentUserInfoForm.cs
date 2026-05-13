using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class StudentUserInfoForm : Form
    {
        private Label lblAccountInfo;
        private DataGridView dgvStudentInfo;

        private TextBox txtOldPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;

        public StudentUserInfoForm()
        {
            Text = "我的用户信息";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadUserInfo();
            LoadStudentInfo();
        }

        private void InitControls()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 120;
            topPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "我的用户信息";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 250;
            lblTitle.Height = 35;

            lblAccountInfo = new Label();
            lblAccountInfo.Left = 20;
            lblAccountInfo.Top = 55;
            lblAccountInfo.Width = 800;
            lblAccountInfo.Height = 50;
            lblAccountInfo.Font = new Font("Microsoft YaHei UI", 10, FontStyle.Regular);

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblAccountInfo);

            Panel passwordPanel = new Panel();
            passwordPanel.Dock = DockStyle.Bottom;
            passwordPanel.Height = 160;
            passwordPanel.BackColor = Color.WhiteSmoke;

            Label lblPwdTitle = new Label();
            lblPwdTitle.Text = "修改密码";
            lblPwdTitle.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            lblPwdTitle.Left = 20;
            lblPwdTitle.Top = 15;
            lblPwdTitle.Width = 150;

            Label lblOld = new Label();
            lblOld.Text = "原密码：";
            lblOld.Left = 20;
            lblOld.Top = 60;
            lblOld.Width = 80;

            txtOldPassword = new TextBox();
            txtOldPassword.Left = 100;
            txtOldPassword.Top = 56;
            txtOldPassword.Width = 160;
            txtOldPassword.PasswordChar = '*';

            Label lblNew = new Label();
            lblNew.Text = "新密码：";
            lblNew.Left = 280;
            lblNew.Top = 60;
            lblNew.Width = 80;

            txtNewPassword = new TextBox();
            txtNewPassword.Left = 360;
            txtNewPassword.Top = 56;
            txtNewPassword.Width = 160;
            txtNewPassword.PasswordChar = '*';

            Label lblConfirm = new Label();
            lblConfirm.Text = "确认密码：";
            lblConfirm.Left = 540;
            lblConfirm.Top = 60;
            lblConfirm.Width = 90;

            txtConfirmPassword = new TextBox();
            txtConfirmPassword.Left = 630;
            txtConfirmPassword.Top = 56;
            txtConfirmPassword.Width = 160;
            txtConfirmPassword.PasswordChar = '*';

            Button btnChangePwd = new Button();
            btnChangePwd.Text = "修改密码";
            btnChangePwd.Left = 100;
            btnChangePwd.Top = 105;
            btnChangePwd.Width = 100;
            btnChangePwd.Height = 30;
            btnChangePwd.Click += BtnChangePwd_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 220;
            btnClear.Top = 105;
            btnClear.Width = 80;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            passwordPanel.Controls.Add(lblPwdTitle);
            passwordPanel.Controls.Add(lblOld);
            passwordPanel.Controls.Add(txtOldPassword);
            passwordPanel.Controls.Add(lblNew);
            passwordPanel.Controls.Add(txtNewPassword);
            passwordPanel.Controls.Add(lblConfirm);
            passwordPanel.Controls.Add(txtConfirmPassword);
            passwordPanel.Controls.Add(btnChangePwd);
            passwordPanel.Controls.Add(btnClear);

            dgvStudentInfo = new DataGridView();
            dgvStudentInfo.Dock = DockStyle.Fill;
            dgvStudentInfo.AllowUserToAddRows = false;
            dgvStudentInfo.ReadOnly = true;
            dgvStudentInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudentInfo.MultiSelect = false;
            dgvStudentInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudentInfo.RowHeadersVisible = false;

            Controls.Add(dgvStudentInfo);
            Controls.Add(passwordPanel);
            Controls.Add(topPanel);
        }

        private void LoadUserInfo()
        {
            if (UserService.CurrentUser == null)
            {
                lblAccountInfo.Text = "当前未登录";
                return;
            }

            lblAccountInfo.Text =
                "账号：" + UserService.CurrentUser.Username +
                "    姓名：" + UserService.CurrentUser.RealName +
                "    角色：" + UserService.CurrentUser.Role +
                "    状态：" + UserService.CurrentUser.Status;
        }

        private void LoadStudentInfo()
        {
            try
            {
                DataTable table = UserAccountService.GetCurrentStudentInfo();
                dgvStudentInfo.DataSource = table;

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("没有找到对应的学生基础信息，请确认 users.real_name 与 students.name 是否一致。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载学生信息失败：\n" + ex.Message);
            }
        }

        private void BtnChangePwd_Click(object sender, EventArgs e)
        {
            bool success = UserAccountService.ChangeCurrentPassword(
                txtOldPassword.Text.Trim(),
                txtNewPassword.Text.Trim(),
                txtConfirmPassword.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearPasswordInput();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearPasswordInput();
        }

        private void ClearPasswordInput()
        {
            txtOldPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
        }
    }
}