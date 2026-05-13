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
    public class HygieneForm : Form
    {
        private DataGridView dgvRecords;
        private DataGridView dgvStatistics;

        private TextBox txtRoomNo;
        private DateTimePicker dtpCheckDate;
        private TextBox txtScore;
        private TextBox txtInspector;
        private TextBox txtRemark;
        private TextBox txtSearch;

        private int selectedId = 0;

        public HygieneForm()
        {
            Text = "卫生检查管理";
            Width = 1000;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadData();
            LoadStatistics();
        }

        private void InitControls()
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 155;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "卫生检查管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 260;
            lblTitle.Height = 30;

            Label lblRoomNo = new Label();
            lblRoomNo.Text = "宿舍号：";
            lblRoomNo.Left = 20;
            lblRoomNo.Top = 60;
            lblRoomNo.Width = 70;

            txtRoomNo = new TextBox();
            txtRoomNo.Left = 90;
            txtRoomNo.Top = 56;
            txtRoomNo.Width = 120;

            Label lblDate = new Label();
            lblDate.Text = "检查日期：";
            lblDate.Left = 230;
            lblDate.Top = 60;
            lblDate.Width = 80;

            dtpCheckDate = new DateTimePicker();
            dtpCheckDate.Left = 310;
            dtpCheckDate.Top = 56;
            dtpCheckDate.Width = 140;
            dtpCheckDate.Format = DateTimePickerFormat.Short;

            Label lblScore = new Label();
            lblScore.Text = "评分：";
            lblScore.Left = 470;
            lblScore.Top = 60;
            lblScore.Width = 60;

            txtScore = new TextBox();
            txtScore.Left = 530;
            txtScore.Top = 56;
            txtScore.Width = 90;

            Label lblInspector = new Label();
            lblInspector.Text = "检查人：";
            lblInspector.Left = 640;
            lblInspector.Top = 60;
            lblInspector.Width = 70;

            txtInspector = new TextBox();
            txtInspector.Left = 710;
            txtInspector.Top = 56;
            txtInspector.Width = 120;

            Label lblRemark = new Label();
            lblRemark.Text = "备注：";
            lblRemark.Left = 20;
            lblRemark.Top = 100;
            lblRemark.Width = 70;

            txtRemark = new TextBox();
            txtRemark.Left = 90;
            txtRemark.Top = 96;
            txtRemark.Width = 530;
            txtRemark.Height = 45;
            txtRemark.Multiline = true;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 650;
            btnAdd.Top = 100;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 735;
            btnUpdate.Top = 100;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 820;
            btnDelete.Top = 100;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 905;
            btnClear.Top = 100;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblRoomNo);
            inputPanel.Controls.Add(txtRoomNo);
            inputPanel.Controls.Add(lblDate);
            inputPanel.Controls.Add(dtpCheckDate);
            inputPanel.Controls.Add(lblScore);
            inputPanel.Controls.Add(txtScore);
            inputPanel.Controls.Add(lblInspector);
            inputPanel.Controls.Add(txtInspector);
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

            Button btnStats = new Button();
            btnStats.Text = "刷新统计";
            btnStats.Left = 550;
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
            split.SplitterDistance = 300;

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
                DataTable table = HygieneService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvRecords.DataSource = table;
                SetRecordHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载卫生检查数据失败：\n" + ex.Message);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                dgvStatistics.DataSource = HygieneService.GetStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载卫生统计数据失败：\n" + ex.Message);
            }
        }

        private void SetRecordHeaders()
        {
            if (dgvRecords.Columns.Count == 0)
            {
                return;
            }

            dgvRecords.Columns["id"].Visible = false;
            dgvRecords.Columns["room_no"].HeaderText = "宿舍号";
            dgvRecords.Columns["check_date"].HeaderText = "检查日期";
            dgvRecords.Columns["score"].HeaderText = "评分";
            dgvRecords.Columns["inspector"].HeaderText = "检查人";
            dgvRecords.Columns["remark"].HeaderText = "备注";
            dgvRecords.Columns["created_at"].HeaderText = "创建时间";
        }

        private HygieneRecord GetRecordFromInput()
        {
            HygieneRecord record = new HygieneRecord();

            record.Id = selectedId;
            record.RoomNo = txtRoomNo.Text.Trim();
            record.CheckDate = dtpCheckDate.Value.Date;

            decimal score = 0;
            decimal.TryParse(txtScore.Text.Trim(), out score);
            record.Score = score;

            record.Inspector = txtInspector.Text.Trim();
            record.Remark = txtRemark.Text.Trim();

            return record;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            HygieneRecord record = GetRecordFromInput();

            bool success = HygieneService.Add(record, out string message);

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
            HygieneRecord record = GetRecordFromInput();

            bool success = HygieneService.Update(record, out string message);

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
                MessageBox.Show("请先选择要删除的卫生检查记录");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该卫生检查记录吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = HygieneService.Delete(
                selectedId,
                txtRoomNo.Text.Trim(),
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
            txtRoomNo.Text = row.Cells["room_no"].Value.ToString();

            if (row.Cells["check_date"].Value != DBNull.Value)
            {
                dtpCheckDate.Value = Convert.ToDateTime(row.Cells["check_date"].Value);
            }

            txtScore.Text = row.Cells["score"].Value.ToString();
            txtInspector.Text = row.Cells["inspector"].Value.ToString();
            txtRemark.Text = row.Cells["remark"].Value.ToString();
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtRoomNo.Text = "";
            dtpCheckDate.Value = DateTime.Now;
            txtScore.Text = "";
            txtInspector.Text = "";
            txtRemark.Text = "";

            dgvRecords.ClearSelection();
        }
    }
}