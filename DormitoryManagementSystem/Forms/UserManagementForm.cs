using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using DormitoryManagementSystem.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class UserManagementForm : Form
    {
        private DataGridView dgvUsers;

        private TextBox txtUsername;
        private TextBox txtRealName;
        private ComboBox cmbRole;
        private ComboBox cmbStatus;
        private TextBox txtManageBuildingId;
        private TextBox txtSearch;

        private int selectedId = 0;

        public UserManagementForm()
        {
            Text = "用户管理";
            Width = 1000;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadData();
        }

        private void InitControls()
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 170;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "系统用户管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 260;
            lblTitle.Height = 30;

            Label lblUsername = new Label();
            lblUsername.Text = "账号名：";
            lblUsername.Left = 20;
            lblUsername.Top = 60;
            lblUsername.Width = 70;

            txtUsername = new TextBox();
            txtUsername.Left = 90;
            txtUsername.Top = 56;
            txtUsername.Width = 140;

            Label lblRealName = new Label();
            lblRealName.Text = "真实姓名：";
            lblRealName.Left = 250;
            lblRealName.Top = 60;
            lblRealName.Width = 80;

            txtRealName = new TextBox();
            txtRealName.Left = 330;
            txtRealName.Top = 56;
            txtRealName.Width = 140;

            Label lblRole = new Label();
            lblRole.Text = "角色：";
            lblRole.Left = 490;
            lblRole.Top = 60;
            lblRole.Width = 60;

            cmbRole = new ComboBox();
            cmbRole.Left = 550;
            cmbRole.Top = 56;
            cmbRole.Width = 140;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Add("系统管理员");
            cmbRole.Items.Add("宿管人员");
            cmbRole.Items.Add("学生");
            cmbRole.Items.Add("辅导员");
            cmbRole.Items.Add("维修人员");
            cmbRole.SelectedIndex = 2;

            Label lblStatus = new Label();
            lblStatus.Text = "状态：";
            lblStatus.Left = 710;
            lblStatus.Top = 60;
            lblStatus.Width = 60;

            cmbStatus = new ComboBox();
            cmbStatus.Left = 770;
            cmbStatus.Top = 56;
            cmbStatus.Width = 120;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("启用");
            cmbStatus.Items.Add("停用");
            cmbStatus.SelectedIndex = 0;

            Label lblBuilding = new Label();
            lblBuilding.Text = "管理楼栋ID：";
            lblBuilding.Left = 20;
            lblBuilding.Top = 100;
            lblBuilding.Width = 90;

            txtManageBuildingId = new TextBox();
            txtManageBuildingId.Left = 110;
            txtManageBuildingId.Top = 96;
            txtManageBuildingId.Width = 120;

            Label lblTip = new Label();
            lblTip.Text = "说明：新增账号默认密码为 123456；学生账号名建议使用学生姓名。";
            lblTip.Left = 250;
            lblTip.Top = 100;
            lblTip.Width = 520;
            lblTip.Height = 25;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 90;
            btnAdd.Top = 130;
            btnAdd.Width = 80;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 180;
            btnUpdate.Top = 130;
            btnUpdate.Width = 80;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 270;
            btnDelete.Top = 130;
            btnDelete.Width = 80;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDelete_Click;

            Button btnResetPwd = new Button();
            btnResetPwd.Text = "重置密码";
            btnResetPwd.Left = 360;
            btnResetPwd.Top = 130;
            btnResetPwd.Width = 90;
            btnResetPwd.Height = 30;
            btnResetPwd.Click += BtnResetPwd_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 460;
            btnClear.Top = 130;
            btnClear.Width = 80;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblUsername);
            inputPanel.Controls.Add(txtUsername);
            inputPanel.Controls.Add(lblRealName);
            inputPanel.Controls.Add(txtRealName);
            inputPanel.Controls.Add(lblRole);
            inputPanel.Controls.Add(cmbRole);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbStatus);
            inputPanel.Controls.Add(lblBuilding);
            inputPanel.Controls.Add(txtManageBuildingId);
            inputPanel.Controls.Add(lblTip);
            inputPanel.Controls.Add(btnAdd);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
            inputPanel.Controls.Add(btnResetPwd);
            inputPanel.Controls.Add(btnClear);

            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 50;
            searchPanel.BackColor = Color.WhiteSmoke;

            Label lblSearch = new Label();
            lblSearch.Text = "查询关键词：";
            lblSearch.Left = 20;
            lblSearch.Top = 16;
            lblSearch.Width = 90;

            txtSearch = new TextBox();
            txtSearch.Left = 110;
            txtSearch.Top = 12;
            txtSearch.Width = 250;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 380;
            btnSearch.Top = 10;
            btnSearch.Width = 80;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearch_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 470;
            btnRefresh.Top = 10;
            btnRefresh.Width = 80;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefresh_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvUsers = new DataGridView();
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.CellClick += DgvUsers_CellClick;

            Controls.Add(dgvUsers);
            Controls.Add(searchPanel);
            Controls.Add(inputPanel);
        }

        private void LoadData()
        {
            try
            {
                DataTable table = UserAccountService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvUsers.DataSource = table;
                SetGridHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载用户数据失败：\n" + ex.Message);
            }
        }

        private void SetGridHeader()
        {
            if (dgvUsers.Columns.Count == 0)
            {
                return;
            }

            if (dgvUsers.Columns["id"] != null)
            {
                dgvUsers.Columns["id"].Visible = false;
            }

            SetHeader("username", "账号名");
            SetHeader("real_name", "真实姓名");
            SetHeader("role", "角色");
            SetHeader("status", "状态");
            SetHeader("manage_building_id", "管理楼栋ID");
            SetHeader("created_at", "创建时间");
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dgvUsers.Columns[columnName] != null)
            {
                dgvUsers.Columns[columnName].HeaderText = headerText;
            }
        }

        private UserAccount GetAccountFromInput()
        {
            UserAccount account = new UserAccount();

            account.Id = selectedId;
            account.Username = txtUsername.Text.Trim();
            account.RealName = txtRealName.Text.Trim();
            account.Role = cmbRole.Text.Trim();
            account.Status = cmbStatus.Text.Trim();

            int buildingId;
            if (int.TryParse(txtManageBuildingId.Text.Trim(), out buildingId))
            {
                account.ManageBuildingId = buildingId;
            }
            else
            {
                account.ManageBuildingId = null;
            }

            return account;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            UserAccount account = GetAccountFromInput();

            bool success = UserAccountService.Add(account, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            UserAccount account = GetAccountFromInput();

            bool success = UserAccountService.Update(account, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("请先选择要删除的账号");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该账号吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = UserAccountService.Delete(
                selectedId,
                txtUsername.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnResetPwd_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("请先选择要重置密码的账号");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要将该账号密码重置为 123456 吗？",
                "重置确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = UserAccountService.ResetPassword(
                selectedId,
                txtUsername.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtUsername.Text = GetCellValue(row, "username");
            txtRealName.Text = GetCellValue(row, "real_name");
            cmbRole.Text = GetCellValue(row, "role");
            cmbStatus.Text = GetCellValue(row, "status");
            txtManageBuildingId.Text = GetCellValue(row, "manage_building_id");
        }

        private string GetCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName] == null)
            {
                return "";
            }

            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
            {
                return "";
            }

            return row.Cells[columnName].Value.ToString();
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtUsername.Text = "";
            txtRealName.Text = "";
            cmbRole.SelectedIndex = 2;
            cmbStatus.SelectedIndex = 0;
            txtManageBuildingId.Text = "";

            dgvUsers.ClearSelection();
        }
    }
}