using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using DormitoryManagementSystem.BLL;
using DormitoryManagementSystem.DAL;

namespace DormitoryManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnLogin;
        private Button btnTestDb;

        public LoginForm()
        {
            Text = "宿舍管理系统 - 登录";
            Width = 420;
            Height = 330;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            InitControls();
        }

        private void InitControls()
        {
            Label lblTitle = new Label
            {
                Text = "宿舍管理系统",
                Font = new Font("Microsoft YaHei UI", 18, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0,
                Top = 25,
                Width = 420,
                Height = 40
            };

            Label lblUsername = new Label
            {
                Text = "用户名：",
                Left = 70,
                Top = 90,
                Width = 80
            };

            txtUsername = new TextBox
            {
                Left = 150,
                Top = 86,
                Width = 180
            };

            Label lblPassword = new Label
            {
                Text = "密码：",
                Left = 70,
                Top = 130,
                Width = 80
            };

            txtPassword = new TextBox
            {
                Left = 150,
                Top = 126,
                Width = 180,
                PasswordChar = '*'
            };

            Label lblRole = new Label
            {
                Text = "角色：",
                Left = 70,
                Top = 170,
                Width = 80
            };

            cmbRole = new ComboBox
            {
                Left = 150,
                Top = 166,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbRole.Items.AddRange(new object[]
            {
                "系统管理员",
                "宿管人员",
                "学生",
                "辅导员",
                "维修人员"
            });

            cmbRole.SelectedIndex = 0;

            btnLogin = new Button
            {
                Text = "登录",
                Left = 150,
                Top = 215,
                Width = 85,
                Height = 35
            };

            btnLogin.Click += BtnLogin_Click;

            btnTestDb = new Button
            {
                Text = "测试数据库",
                Left = 245,
                Top = 215,
                Width = 85,
                Height = 35
            };

            btnTestDb.Click += BtnTestDb_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(btnLogin);
            Controls.Add(btnTestDb);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();

            try
            {
                bool success = UserService.Login(username, password, role, out string message);

                if (!success)
                {
                    MessageBox.Show(message, "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(message, "登录成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MainForm mainForm = new MainForm();
                mainForm.Show();

                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "登录时发生错误：\n" + ex.Message,
                    "系统错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnTestDb_Click(object sender, EventArgs e)
        {
            bool ok = DbHelper.TestConnection();

            if (ok)
            {
                MessageBox.Show("数据库连接成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("数据库连接失败，请检查 MySQL 是否启动、账号密码是否正确", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}