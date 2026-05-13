using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class TransferApplicationForm : Form
    {
        private DataGridView dgvApplications;
        private ComboBox cmbTargetBed;
        private TextBox txtReason;
        private TextBox txtReviewRemark;
        private ComboBox cmbReviewStatus;
        private TextBox txtSearch;

        private Button btnSubmit;
        private Button btnReview;

        private int selectedApplicationId = 0;

        public TransferApplicationForm()
        {
            Text = "调宿申请管理";
            Width = 1050;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            SetPermission();
            LoadFreeBeds();
            LoadData();
        }

        private void InitControls()
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 190;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "调宿申请管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 260;

            Label lblTarget = new Label();
            lblTarget.Text = "目标床位：";
            lblTarget.Left = 20;
            lblTarget.Top = 60;
            lblTarget.Width = 80;

            cmbTargetBed = new ComboBox();
            cmbTargetBed.Left = 100;
            cmbTargetBed.Top = 56;
            cmbTargetBed.Width = 260;
            cmbTargetBed.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblReason = new Label();
            lblReason.Text = "调宿原因：";
            lblReason.Left = 20;
            lblReason.Top = 100;
            lblReason.Width = 80;

            txtReason = new TextBox();
            txtReason.Left = 100;
            txtReason.Top = 96;
            txtReason.Width = 430;
            txtReason.Height = 70;
            txtReason.Multiline = true;

            btnSubmit = new Button();
            btnSubmit.Text = "提交调宿申请";
            btnSubmit.Left = 390;
            btnSubmit.Top = 56;
            btnSubmit.Width = 140;
            btnSubmit.Height = 30;
            btnSubmit.Click += BtnSubmit_Click;

            Label lblReviewStatus = new Label();
            lblReviewStatus.Text = "审核结果：";
            lblReviewStatus.Left = 570;
            lblReviewStatus.Top = 60;
            lblReviewStatus.Width = 80;

            cmbReviewStatus = new ComboBox();
            cmbReviewStatus.Left = 650;
            cmbReviewStatus.Top = 56;
            cmbReviewStatus.Width = 120;
            cmbReviewStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReviewStatus.Items.Add("已通过");
            cmbReviewStatus.Items.Add("已驳回");
            cmbReviewStatus.SelectedIndex = 0;

            Label lblReviewRemark = new Label();
            lblReviewRemark.Text = "审核备注：";
            lblReviewRemark.Left = 570;
            lblReviewRemark.Top = 100;
            lblReviewRemark.Width = 80;

            txtReviewRemark = new TextBox();
            txtReviewRemark.Left = 650;
            txtReviewRemark.Top = 96;
            txtReviewRemark.Width = 260;
            txtReviewRemark.Height = 70;
            txtReviewRemark.Multiline = true;

            btnReview = new Button();
            btnReview.Text = "审核申请";
            btnReview.Left = 790;
            btnReview.Top = 56;
            btnReview.Width = 120;
            btnReview.Height = 30;
            btnReview.Click += BtnReview_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblTarget);
            inputPanel.Controls.Add(cmbTargetBed);
            inputPanel.Controls.Add(lblReason);
            inputPanel.Controls.Add(txtReason);
            inputPanel.Controls.Add(btnSubmit);
            inputPanel.Controls.Add(lblReviewStatus);
            inputPanel.Controls.Add(cmbReviewStatus);
            inputPanel.Controls.Add(lblReviewRemark);
            inputPanel.Controls.Add(txtReviewRemark);
            inputPanel.Controls.Add(btnReview);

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

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvApplications = new DataGridView();
            dgvApplications.Dock = DockStyle.Fill;
            dgvApplications.ReadOnly = true;
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.CellClick += DgvApplications_CellClick;

            Controls.Add(dgvApplications);
            Controls.Add(searchPanel);
            Controls.Add(inputPanel);
        }

        private void SetPermission()
        {
            string role = UserService.CurrentUser == null ? "" : UserService.CurrentUser.Role;

            bool isStudent = role == "学生";
            bool canReview = role == "系统管理员" || role == "宿管人员" || role == "辅导员";

            cmbTargetBed.Enabled = isStudent;
            txtReason.ReadOnly = !isStudent;
            btnSubmit.Enabled = isStudent;

            cmbReviewStatus.Enabled = canReview;
            txtReviewRemark.ReadOnly = !canReview;
            btnReview.Enabled = canReview;
        }

        private void LoadFreeBeds()
        {
            try
            {
                DataTable table = AccommodationService.GetFreeBeds();
                cmbTargetBed.DataSource = table;
                cmbTargetBed.DisplayMember = "bed_name";
                cmbTargetBed.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载空床位失败：\n" + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                DataTable table = TransferService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvApplications.DataSource = table;
                SetHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载调宿申请失败：\n" + ex.Message);
            }
        }

        private void SetHeaders()
        {
            if (dgvApplications.Columns.Count == 0)
            {
                return;
            }

            HideColumn("id");
            HideColumn("student_id");
            HideColumn("current_bed_id");
            HideColumn("target_bed_id");

            SetHeader("student_no", "学号");
            SetHeader("student_name", "姓名");
            SetHeader("current_bed_name", "当前床位");
            SetHeader("target_bed_name", "目标床位");
            SetHeader("reason", "调宿原因");
            SetHeader("status", "状态");
            SetHeader("reviewer", "审核人");
            SetHeader("review_remark", "审核备注");
            SetHeader("created_at", "申请时间");
            SetHeader("reviewed_at", "审核时间");
        }

        private void HideColumn(string columnName)
        {
            if (dgvApplications.Columns[columnName] != null)
            {
                dgvApplications.Columns[columnName].Visible = false;
            }
        }

        private void SetHeader(string columnName, string header)
        {
            if (dgvApplications.Columns[columnName] != null)
            {
                dgvApplications.Columns[columnName].HeaderText = header;
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbTargetBed.SelectedValue == null)
            {
                MessageBox.Show("请选择目标床位");
                return;
            }

            int targetBedId = Convert.ToInt32(cmbTargetBed.SelectedValue);

            bool success = TransferService.AddApplication(
                targetBedId,
                txtReason.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                txtReason.Text = "";
                LoadFreeBeds();
                LoadData();
            }
        }

        private void BtnReview_Click(object sender, EventArgs e)
        {
            if (selectedApplicationId <= 0)
            {
                MessageBox.Show("请先选择要审核的申请");
                return;
            }

            bool success = TransferService.ReviewApplication(
                selectedApplicationId,
                cmbReviewStatus.Text.Trim(),
                txtReviewRemark.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                selectedApplicationId = 0;
                txtReviewRemark.Text = "";
                LoadFreeBeds();
                LoadData();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadFreeBeds();
            LoadData();
        }

        private void DgvApplications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvApplications.Rows[e.RowIndex];

            selectedApplicationId = Convert.ToInt32(row.Cells["id"].Value);

            if (dgvApplications.Columns["review_remark"] != null)
            {
                object value = row.Cells["review_remark"].Value;
                txtReviewRemark.Text = value == null || value == DBNull.Value ? "" : value.ToString();
            }

            if (dgvApplications.Columns["status"] != null)
            {
                object value = row.Cells["status"].Value;
                string status = value == null || value == DBNull.Value ? "" : value.ToString();

                if (status == "已通过" || status == "已驳回")
                {
                    cmbReviewStatus.Text = status;
                }
            }
        }
    }
}
