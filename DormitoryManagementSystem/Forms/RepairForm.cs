using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using DormitoryManagementSystem.Models;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class RepairForm : Form
    {
        private DataGridView dgvRepairs;

        private TextBox txtRepairNo;
        private TextBox txtStudentNo;
        private TextBox txtStudentName;
        private TextBox txtRoomNo;
        private ComboBox cmbRepairType;
        private TextBox txtDescription;
        private TextBox txtContactPhone;
        private ComboBox cmbStatus;
        private TextBox txtHandler;
        private TextBox txtResult;
        private TextBox txtSearch;

        private int selectedId = 0;

        public RepairForm()
        {
            Text = "报修与维护管理";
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
            inputPanel.Height = 230;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "报修与维护管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 260;
            lblTitle.Height = 30;

            Label lblRepairNo = new Label();
            lblRepairNo.Text = "报修单号：";
            lblRepairNo.Left = 20;
            lblRepairNo.Top = 60;
            lblRepairNo.Width = 80;

            txtRepairNo = new TextBox();
            txtRepairNo.Left = 100;
            txtRepairNo.Top = 56;
            txtRepairNo.Width = 150;
            txtRepairNo.ReadOnly = true;

            Label lblStudentNo = new Label();
            lblStudentNo.Text = "学号：";
            lblStudentNo.Left = 270;
            lblStudentNo.Top = 60;
            lblStudentNo.Width = 60;

            txtStudentNo = new TextBox();
            txtStudentNo.Left = 330;
            txtStudentNo.Top = 56;
            txtStudentNo.Width = 120;

            Label lblStudentName = new Label();
            lblStudentName.Text = "姓名：";
            lblStudentName.Left = 470;
            lblStudentName.Top = 60;
            lblStudentName.Width = 60;

            txtStudentName = new TextBox();
            txtStudentName.Left = 530;
            txtStudentName.Top = 56;
            txtStudentName.Width = 120;

            Label lblRoomNo = new Label();
            lblRoomNo.Text = "宿舍号：";
            lblRoomNo.Left = 670;
            lblRoomNo.Top = 60;
            lblRoomNo.Width = 70;

            txtRoomNo = new TextBox();
            txtRoomNo.Left = 740;
            txtRoomNo.Top = 56;
            txtRoomNo.Width = 120;

            Label lblRepairType = new Label();
            lblRepairType.Text = "报修类型：";
            lblRepairType.Left = 20;
            lblRepairType.Top = 100;
            lblRepairType.Width = 80;

            cmbRepairType = new ComboBox();
            cmbRepairType.Left = 100;
            cmbRepairType.Top = 96;
            cmbRepairType.Width = 150;
            cmbRepairType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRepairType.Items.Add("水电维修");
            cmbRepairType.Items.Add("家具维修");
            cmbRepairType.Items.Add("门窗维修");
            cmbRepairType.Items.Add("网络维修");
            cmbRepairType.Items.Add("其他");
            cmbRepairType.SelectedIndex = 0;

            Label lblPhone = new Label();
            lblPhone.Text = "联系电话：";
            lblPhone.Left = 270;
            lblPhone.Top = 100;
            lblPhone.Width = 80;

            txtContactPhone = new TextBox();
            txtContactPhone.Left = 350;
            txtContactPhone.Top = 96;
            txtContactPhone.Width = 130;

            Label lblStatus = new Label();
            lblStatus.Text = "状态：";
            lblStatus.Left = 500;
            lblStatus.Top = 100;
            lblStatus.Width = 60;

            cmbStatus = new ComboBox();
            cmbStatus.Left = 560;
            cmbStatus.Top = 96;
            cmbStatus.Width = 120;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("待处理");
            cmbStatus.Items.Add("维修中");
            cmbStatus.Items.Add("已完成");
            cmbStatus.Items.Add("已取消");
            cmbStatus.SelectedIndex = 0;

            Label lblHandler = new Label();
            lblHandler.Text = "处理人：";
            lblHandler.Left = 700;
            lblHandler.Top = 100;
            lblHandler.Width = 70;

            txtHandler = new TextBox();
            txtHandler.Left = 770;
            txtHandler.Top = 96;
            txtHandler.Width = 120;

            Label lblDescription = new Label();
            lblDescription.Text = "问题描述：";
            lblDescription.Left = 20;
            lblDescription.Top = 140;
            lblDescription.Width = 80;

            txtDescription = new TextBox();
            txtDescription.Left = 100;
            txtDescription.Top = 136;
            txtDescription.Width = 380;
            txtDescription.Height = 55;
            txtDescription.Multiline = true;

            Label lblResult = new Label();
            lblResult.Text = "处理结果：";
            lblResult.Left = 500;
            lblResult.Top = 140;
            lblResult.Width = 80;

            txtResult = new TextBox();
            txtResult.Left = 580;
            txtResult.Top = 136;
            txtResult.Width = 310;
            txtResult.Height = 55;
            txtResult.Multiline = true;

            Button btnAdd = new Button();
            btnAdd.Text = "新增报修";
            btnAdd.Left = 100;
            btnAdd.Top = 198;
            btnAdd.Width = 90;
            btnAdd.Height = 28;
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改报修";
            btnUpdate.Left = 200;
            btnUpdate.Top = 198;
            btnUpdate.Width = 90;
            btnUpdate.Height = 28;
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除报修";
            btnDelete.Left = 300;
            btnDelete.Top = 198;
            btnDelete.Width = 90;
            btnDelete.Height = 28;
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 400;
            btnClear.Top = 198;
            btnClear.Width = 90;
            btnClear.Height = 28;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblRepairNo);
            inputPanel.Controls.Add(txtRepairNo);
            inputPanel.Controls.Add(lblStudentNo);
            inputPanel.Controls.Add(txtStudentNo);
            inputPanel.Controls.Add(lblStudentName);
            inputPanel.Controls.Add(txtStudentName);
            inputPanel.Controls.Add(lblRoomNo);
            inputPanel.Controls.Add(txtRoomNo);
            inputPanel.Controls.Add(lblRepairType);
            inputPanel.Controls.Add(cmbRepairType);
            inputPanel.Controls.Add(lblPhone);
            inputPanel.Controls.Add(txtContactPhone);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbStatus);
            inputPanel.Controls.Add(lblHandler);
            inputPanel.Controls.Add(txtHandler);
            inputPanel.Controls.Add(lblDescription);
            inputPanel.Controls.Add(txtDescription);
            inputPanel.Controls.Add(lblResult);
            inputPanel.Controls.Add(txtResult);
            inputPanel.Controls.Add(btnAdd);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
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
            txtSearch.Width = 240;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 370;
            btnSearch.Top = 10;
            btnSearch.Width = 80;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearch_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 460;
            btnRefresh.Top = 10;
            btnRefresh.Width = 80;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefresh_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvRepairs = new DataGridView();
            dgvRepairs.Dock = DockStyle.Fill;
            dgvRepairs.AllowUserToAddRows = false;
            dgvRepairs.ReadOnly = true;
            dgvRepairs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairs.MultiSelect = false;
            dgvRepairs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairs.CellClick += DgvRepairs_CellClick;

            Controls.Add(dgvRepairs);
            Controls.Add(searchPanel);
            Controls.Add(inputPanel);
        }

        private void LoadData()
        {
            try
            {
                DataTable table = RepairService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvRepairs.DataSource = table;
                SetGridHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载报修数据失败：\n" + ex.Message);
            }
        }

        private void SetGridHeader()
        {
            if (dgvRepairs.Columns.Count == 0)
            {
                return;
            }

            dgvRepairs.Columns["id"].Visible = false;
            dgvRepairs.Columns["repair_no"].HeaderText = "报修单号";
            dgvRepairs.Columns["student_no"].HeaderText = "学号";
            dgvRepairs.Columns["student_name"].HeaderText = "姓名";
            dgvRepairs.Columns["room_no"].HeaderText = "宿舍号";
            dgvRepairs.Columns["repair_type"].HeaderText = "报修类型";
            dgvRepairs.Columns["description"].HeaderText = "问题描述";
            dgvRepairs.Columns["contact_phone"].HeaderText = "联系电话";
            dgvRepairs.Columns["status"].HeaderText = "状态";
            dgvRepairs.Columns["handler"].HeaderText = "处理人";
            dgvRepairs.Columns["result"].HeaderText = "处理结果";
            dgvRepairs.Columns["created_at"].HeaderText = "创建时间";
            dgvRepairs.Columns["updated_at"].HeaderText = "更新时间";
        }

        private Repair GetRepairFromInput()
        {
            Repair repair = new Repair();

            repair.Id = selectedId;
            repair.RepairNo = txtRepairNo.Text.Trim();
            repair.StudentNo = txtStudentNo.Text.Trim();
            repair.StudentName = txtStudentName.Text.Trim();
            repair.RoomNo = txtRoomNo.Text.Trim();
            repair.RepairType = cmbRepairType.Text.Trim();
            repair.Description = txtDescription.Text.Trim();
            repair.ContactPhone = txtContactPhone.Text.Trim();
            repair.Status = cmbStatus.Text.Trim();
            repair.Handler = txtHandler.Text.Trim();
            repair.Result = txtResult.Text.Trim();

            return repair;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Repair repair = GetRepairFromInput();

            bool success = RepairService.Add(repair, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Repair repair = GetRepairFromInput();

            bool success = RepairService.Update(repair, out string message);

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
                MessageBox.Show("请先选择要删除的报修记录");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该报修记录吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = RepairService.Delete(
                selectedId,
                txtRepairNo.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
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

        private void DgvRepairs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvRepairs.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtRepairNo.Text = row.Cells["repair_no"].Value.ToString();
            txtStudentNo.Text = row.Cells["student_no"].Value.ToString();
            txtStudentName.Text = row.Cells["student_name"].Value.ToString();
            txtRoomNo.Text = row.Cells["room_no"].Value.ToString();
            cmbRepairType.Text = row.Cells["repair_type"].Value.ToString();
            txtDescription.Text = row.Cells["description"].Value.ToString();
            txtContactPhone.Text = row.Cells["contact_phone"].Value.ToString();
            cmbStatus.Text = row.Cells["status"].Value.ToString();
            txtHandler.Text = row.Cells["handler"].Value.ToString();
            txtResult.Text = row.Cells["result"].Value.ToString();
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtRepairNo.Text = "";
            txtStudentNo.Text = "";
            txtStudentName.Text = "";
            txtRoomNo.Text = "";
            cmbRepairType.SelectedIndex = 0;
            txtDescription.Text = "";
            txtContactPhone.Text = "";
            cmbStatus.SelectedIndex = 0;
            txtHandler.Text = "";
            txtResult.Text = "";

            dgvRepairs.ClearSelection();
        }
    }
}