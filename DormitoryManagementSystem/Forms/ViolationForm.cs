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
    public class ViolationForm : Form
    {
        private DataGridView dgvRecords;
        private DataGridView dgvStatistics;

        private TextBox txtStudentNo;
        private TextBox txtStudentName;
        private TextBox txtRoomNo;
        private ComboBox cmbViolationType;
        private DateTimePicker dtpViolationTime;
        private TextBox txtScoreDeduct;
        private TextBox txtHandler;
        private TextBox txtResult;
        private TextBox txtRemark;
        private TextBox txtSearch;

        private int selectedId = 0;

        public ViolationForm()
        {
            Text = "违纪管理";
            Width = 1050;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadData();
            LoadStatistics();
        }

        private void InitControls()
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 210;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "违纪管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 200;
            lblTitle.Height = 30;

            Label lblStudentNo = new Label();
            lblStudentNo.Text = "学号：";
            lblStudentNo.Left = 20;
            lblStudentNo.Top = 60;
            lblStudentNo.Width = 70;

            txtStudentNo = new TextBox();
            txtStudentNo.Left = 90;
            txtStudentNo.Top = 56;
            txtStudentNo.Width = 130;

            Label lblStudentName = new Label();
            lblStudentName.Text = "姓名：";
            lblStudentName.Left = 240;
            lblStudentName.Top = 60;
            lblStudentName.Width = 70;

            txtStudentName = new TextBox();
            txtStudentName.Left = 310;
            txtStudentName.Top = 56;
            txtStudentName.Width = 130;

            Label lblRoomNo = new Label();
            lblRoomNo.Text = "宿舍号：";
            lblRoomNo.Left = 460;
            lblRoomNo.Top = 60;
            lblRoomNo.Width = 70;

            txtRoomNo = new TextBox();
            txtRoomNo.Left = 530;
            txtRoomNo.Top = 56;
            txtRoomNo.Width = 120;

            Label lblType = new Label();
            lblType.Text = "违纪类型：";
            lblType.Left = 670;
            lblType.Top = 60;
            lblType.Width = 80;

            cmbViolationType = new ComboBox();
            cmbViolationType.Left = 750;
            cmbViolationType.Top = 56;
            cmbViolationType.Width = 140;
            cmbViolationType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbViolationType.Items.Add("晚归");
            cmbViolationType.Items.Add("未归");
            cmbViolationType.Items.Add("违规用电");
            cmbViolationType.Items.Add("违规用品");
            cmbViolationType.Items.Add("卫生违纪");
            cmbViolationType.Items.Add("噪音扰民");
            cmbViolationType.Items.Add("其他");
            cmbViolationType.SelectedIndex = 0;

            Label lblTime = new Label();
            lblTime.Text = "违纪时间：";
            lblTime.Left = 20;
            lblTime.Top = 100;
            lblTime.Width = 80;

            dtpViolationTime = new DateTimePicker();
            dtpViolationTime.Left = 100;
            dtpViolationTime.Top = 96;
            dtpViolationTime.Width = 170;
            dtpViolationTime.Format = DateTimePickerFormat.Custom;
            dtpViolationTime.CustomFormat = "yyyy-MM-dd HH:mm";

            Label lblDeduct = new Label();
            lblDeduct.Text = "扣分：";
            lblDeduct.Left = 290;
            lblDeduct.Top = 100;
            lblDeduct.Width = 60;

            txtScoreDeduct = new TextBox();
            txtScoreDeduct.Left = 350;
            txtScoreDeduct.Top = 96;
            txtScoreDeduct.Width = 90;

            Label lblHandler = new Label();
            lblHandler.Text = "处理人：";
            lblHandler.Left = 460;
            lblHandler.Top = 100;
            lblHandler.Width = 70;

            txtHandler = new TextBox();
            txtHandler.Left = 530;
            txtHandler.Top = 96;
            txtHandler.Width = 120;

            Label lblResult = new Label();
            lblResult.Text = "处理结果：";
            lblResult.Left = 670;
            lblResult.Top = 100;
            lblResult.Width = 80;

            txtResult = new TextBox();
            txtResult.Left = 750;
            txtResult.Top = 96;
            txtResult.Width = 230;

            Label lblRemark = new Label();
            lblRemark.Text = "备注：";
            lblRemark.Left = 20;
            lblRemark.Top = 140;
            lblRemark.Width = 70;

            txtRemark = new TextBox();
            txtRemark.Left = 90;
            txtRemark.Top = 136;
            txtRemark.Width = 560;
            txtRemark.Height = 55;
            txtRemark.Multiline = true;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 680;
            btnAdd.Top = 145;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 765;
            btnUpdate.Top = 145;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 850;
            btnDelete.Top = 145;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 935;
            btnClear.Top = 145;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblStudentNo);
            inputPanel.Controls.Add(txtStudentNo);
            inputPanel.Controls.Add(lblStudentName);
            inputPanel.Controls.Add(txtStudentName);
            inputPanel.Controls.Add(lblRoomNo);
            inputPanel.Controls.Add(txtRoomNo);
            inputPanel.Controls.Add(lblType);
            inputPanel.Controls.Add(cmbViolationType);
            inputPanel.Controls.Add(lblTime);
            inputPanel.Controls.Add(dtpViolationTime);
            inputPanel.Controls.Add(lblDeduct);
            inputPanel.Controls.Add(txtScoreDeduct);
            inputPanel.Controls.Add(lblHandler);
            inputPanel.Controls.Add(txtHandler);
            inputPanel.Controls.Add(lblResult);
            inputPanel.Controls.Add(txtResult);
            inputPanel.Controls.Add(lblRemark);
            inputPanel.Controls.Add(txtRemark);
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
            txtSearch.Width = 260;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 390;
            btnSearch.Top = 10;
            btnSearch.Width = 80;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearch_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 480;
            btnRefresh.Top = 10;
            btnRefresh.Width = 80;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefresh_Click;

            Button btnStats = new Button();
            btnStats.Text = "刷新统计";
            btnStats.Left = 570;
            btnStats.Top = 10;
            btnStats.Width = 90;
            btnStats.Height = 28;
            btnStats.Click += BtnStats_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);
            searchPanel.Controls.Add(btnStats);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 330;

            dgvRecords = new DataGridView();
            dgvRecords.Dock = DockStyle.Fill;
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.ReadOnly = true;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.MultiSelect = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.CellClick += DgvRecords_CellClick;

            dgvStatistics = new DataGridView();
            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            split.Panel1.Controls.Add(dgvRecords);
            split.Panel2.Controls.Add(dgvStatistics);

            Controls.Add(split);
            Controls.Add(searchPanel);
            Controls.Add(inputPanel);
        }

        private void LoadData()
        {
            try
            {
                DataTable table = ViolationService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvRecords.DataSource = table;
                SetRecordHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载违纪记录失败：\n" + ex.Message);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                dgvStatistics.DataSource = ViolationService.GetStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载违纪统计失败：\n" + ex.Message);
            }
        }

        private void SetRecordHeaders()
        {
            if (dgvRecords.Columns.Count == 0)
            {
                return;
            }

            dgvRecords.Columns["id"].Visible = false;
            dgvRecords.Columns["student_no"].HeaderText = "学号";
            dgvRecords.Columns["student_name"].HeaderText = "姓名";
            dgvRecords.Columns["room_no"].HeaderText = "宿舍号";
            dgvRecords.Columns["violation_type"].HeaderText = "违纪类型";
            dgvRecords.Columns["violation_time"].HeaderText = "违纪时间";
            dgvRecords.Columns["score_deduct"].HeaderText = "扣分";
            dgvRecords.Columns["handler"].HeaderText = "处理人";
            dgvRecords.Columns["result"].HeaderText = "处理结果";
            dgvRecords.Columns["remark"].HeaderText = "备注";
            dgvRecords.Columns["created_at"].HeaderText = "创建时间";
        }

        private ViolationRecord GetRecordFromInput()
        {
            ViolationRecord record = new ViolationRecord();

            record.Id = selectedId;
            record.StudentNo = txtStudentNo.Text.Trim();
            record.StudentName = txtStudentName.Text.Trim();
            record.RoomNo = txtRoomNo.Text.Trim();
            record.ViolationType = cmbViolationType.Text.Trim();
            record.ViolationTime = dtpViolationTime.Value;

            int deduct = 0;
            int.TryParse(txtScoreDeduct.Text.Trim(), out deduct);
            record.ScoreDeduct = deduct;

            record.Handler = txtHandler.Text.Trim();
            record.Result = txtResult.Text.Trim();
            record.Remark = txtRemark.Text.Trim();

            return record;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ViolationRecord record = GetRecordFromInput();

            bool success = ViolationService.Add(record, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
                LoadStatistics();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            ViolationRecord record = GetRecordFromInput();

            bool success = ViolationService.Update(record, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
                LoadStatistics();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("请先选择要删除的违纪记录");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该违纪记录吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = ViolationService.Delete(
                selectedId,
                txtStudentNo.Text.Trim(),
                txtStudentName.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
                LoadStatistics();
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

        private void BtnStats_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void DgvRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvRecords.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtStudentNo.Text = row.Cells["student_no"].Value.ToString();
            txtStudentName.Text = row.Cells["student_name"].Value.ToString();
            txtRoomNo.Text = row.Cells["room_no"].Value.ToString();
            cmbViolationType.Text = row.Cells["violation_type"].Value.ToString();

            if (row.Cells["violation_time"].Value != DBNull.Value)
            {
                dtpViolationTime.Value = Convert.ToDateTime(row.Cells["violation_time"].Value);
            }

            txtScoreDeduct.Text = row.Cells["score_deduct"].Value.ToString();
            txtHandler.Text = row.Cells["handler"].Value.ToString();
            txtResult.Text = row.Cells["result"].Value.ToString();
            txtRemark.Text = row.Cells["remark"].Value.ToString();
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtStudentNo.Text = "";
            txtStudentName.Text = "";
            txtRoomNo.Text = "";
            cmbViolationType.SelectedIndex = 0;
            dtpViolationTime.Value = DateTime.Now;
            txtScoreDeduct.Text = "";
            txtHandler.Text = "";
            txtResult.Text = "";
            txtRemark.Text = "";

            dgvRecords.ClearSelection();
        }
    }
}