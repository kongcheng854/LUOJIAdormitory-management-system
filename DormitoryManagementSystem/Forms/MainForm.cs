using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using DormitoryManagementSystem.BLL;

namespace DormitoryManagementSystem.Forms
{
    public class MainForm : Form
    {
        private Panel leftPanel;
        private Panel contentPanel;
        private Label lblUserInfo;

        public MainForm()
        {
            Text = "宿舍管理系统 - 主界面";
            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            FormClosing += MainForm_FormClosing;

            InitControls();
            LoadMenusByRole();
        }

        private void InitControls()
        {
            leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(235, 240, 245)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            lblUserInfo = new Label
            {
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Microsoft YaHei UI", 10, FontStyle.Bold)
            };

            if (UserService.CurrentUser != null)
            {
                lblUserInfo.Text =
                    $"当前用户：{UserService.CurrentUser.RealName}\n角色：{UserService.CurrentUser.Role}";
            }

            leftPanel.Controls.Add(lblUserInfo);

            Controls.Add(contentPanel);
            Controls.Add(leftPanel);
        }

        private void LoadMenusByRole()
        {
            if (UserService.CurrentUser == null)
            {
                MessageBox.Show("用户信息不存在，请重新登录");
                Close();
                return;
            }

            string role = UserService.CurrentUser.Role;

            int top = 90;

            if (role == "系统管理员")
            {
                AddMenuButton("用户管理", top, () => OpenChildForm(new UserManagementForm())); top += 45;
                AddMenuButton("学生信息管理", top, () => OpenChildForm(new StudentForm())); top += 45;
                AddMenuButton("宿舍信息管理", top, () => OpenChildForm(new DormitoryForm())); top += 45;
                AddMenuButton("报修管理", top, () => OpenChildForm(new RepairForm())); top += 45;
                AddMenuButton("卫生检查", top, () => OpenChildForm(new HygieneForm())); top += 45;
                AddMenuButton("违纪管理", top, () => OpenChildForm(new ViolationForm())); top += 45;
                AddMenuButton("公告通知", top, () => OpenChildForm(new NoticeForm())); top += 45;
                AddMenuButton("数据统计", top, () => OpenChildForm(new StatisticsForm())); top += 45;
            }
            else if (role == "宿管人员")
            {
                AddMenuButton("学生信息管理", top, () => OpenChildForm(new StudentForm())); top += 45;
                AddMenuButton("宿舍信息管理", top, () => OpenChildForm(new DormitoryForm())); top += 45;
                AddMenuButton("报修处理", top, () => OpenChildForm(new RepairForm())); top += 45;
                AddMenuButton("卫生检查", top, () => OpenChildForm(new HygieneForm())); top += 45;
                AddMenuButton("违纪登记", top, () => OpenChildForm(new ViolationForm())); top += 45;
                AddMenuButton("公告查看", top, () => OpenChildForm(new NoticeForm())); top += 45;
                AddMenuButton("数据统计", top, () => OpenChildForm(new StatisticsForm())); top += 45;
            }
            else if (role == "学生")
            {
                AddMenuButton("我的用户信息", top, () => OpenChildForm(new StudentUserInfoForm())); top += 45;
                AddMenuButton("我的住宿信息", top, () => ShowPlaceholder("我的住宿信息")); top += 45;
                AddMenuButton("提交报修", top, () => OpenChildForm(new RepairForm())); top += 45;
                AddMenuButton("查看报修进度", top, () => OpenChildForm(new RepairForm())); top += 45;
                AddMenuButton("公告查看", top, () => OpenChildForm(new NoticeForm())); top += 45;
            }
            else if (role == "辅导员")
            {
                AddMenuButton("学生住宿查询", top, () => OpenChildForm(new CounselorAccommodationQueryForm())); top += 45;
                AddMenuButton("调宿审批", top, () => OpenChildForm(new TransferApplicationForm())); top += 45;
                AddMenuButton("违纪记录查看", top, () => OpenChildForm(new ViolationForm())); top += 45;
                AddMenuButton("公告查看", top, () => OpenChildForm(new NoticeForm())); top += 45;
            }
            else if (role == "维修人员")
            {
                AddMenuButton("维修任务", top, () => OpenChildForm(new RepairForm())); top += 45;
                AddMenuButton("更新维修状态", top, () => OpenChildForm(new RepairForm())); top += 45;
            }

            AddMenuButton("退出登录", top + 20, Logout);
        }

        private void AddMenuButton(string text, int top, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Left = 20,
                Top = top,
                Width = 175,
                Height = 35,
                FlatStyle = FlatStyle.Flat
            };

            button.Click += (s, e) => action();

            leftPanel.Controls.Add(button);
        }

        private void OpenChildForm(Form childForm)
        {
            contentPanel.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void ShowPlaceholder(string moduleName)
        {
            contentPanel.Controls.Clear();

            Label label = new Label
            {
                Text = moduleName + "\n\n该模块后续继续编写。",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Microsoft YaHei UI", 22, FontStyle.Bold)
            };

            contentPanel.Controls.Add(label);
        }

        private void Logout()
        {
            DialogResult result = MessageBox.Show(
                "确定要退出登录吗？",
                "提示",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            UserService.Logout();

            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            Hide();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
