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
    public class NoticeForm : Form
    {
        private DataGridView dgvNotices;

        private TextBox txtTitle;
        private ComboBox cmbNoticeType;
        private ComboBox cmbTargetScope;
        private ComboBox cmbStatus;
        private TextBox txtPublisher;
        private TextBox txtContent;
        private TextBox txtSearch;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private int selectedId = 0;

        public NoticeForm()
        {
            Text = "公告通知管理";
            Width = 1050;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            SetPermission();
            LoadData();
        }

        private void InitControls()
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 230;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitleMain = new Label();
            lblTitleMain.Text = "公告通知管理";
            lblTitleMain.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitleMain.Left = 20;
            lblTitleMain.Top = 15;
            lblTitleMain.Width = 260;
            lblTitleMain.Height = 30;

            Label lblTitle = new Label();
            lblTitle.Text = "公告标题：";
            lblTitle.Left = 20;
            lblTitle.Top = 60;
            lblTitle.Width = 80;

            txtTitle = new TextBox();
            txtTitle.Left = 100;
            txtTitle.Top = 56;
            txtTitle.Width = 280;

            Label lblType = new Label();
            lblType.Text = "公告类型：";
            lblType.Left = 400;
            lblType.Top = 60;
            lblType.Width = 80;

            cmbNoticeType = new ComboBox();
            cmbNoticeType.Left = 480;
            cmbNoticeType.Top = 56;
            cmbNoticeType.Width = 140;
            cmbNoticeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNoticeType.Items.Add("安全通知");
            cmbNoticeType.Items.Add("卫生检查");
            cmbNoticeType.Items.Add("停水停电");
            cmbNoticeType.Items.Add("门禁调整");
            cmbNoticeType.Items.Add("报修通知");
            cmbNoticeType.Items.Add("其他");
            cmbNoticeType.SelectedIndex = 0;

            Label lblScope = new Label();
            lblScope.Text = "接收范围：";
            lblScope.Left = 640;
            lblScope.Top = 60;
            lblScope.Width = 80;

            cmbTargetScope = new ComboBox();
            cmbTargetScope.Left = 720;
            cmbTargetScope.Top = 56;
            cmbTargetScope.Width = 140;
            cmbTargetScope.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTargetScope.Items.Add("全体");
            cmbTargetScope.Items.Add("学生");
            cmbTargetScope.Items.Add("宿管人员");
            cmbTargetScope.Items.Add("辅导员");
            cmbTargetScope.Items.Add("维修人员");
            cmbTargetScope.SelectedIndex = 0;

            Label lblPublisher = new Label();
            lblPublisher.Text = "发布人：";
            lblPublisher.Left = 20;
            lblPublisher.Top = 100;
            lblPublisher.Width = 80;

            txtPublisher = new TextBox();
            txtPublisher.Left = 100;
            txtPublisher.Top = 96;
            txtPublisher.Width = 150;

            if (UserService.CurrentUser != null)
            {
                txtPublisher.Text = UserService.CurrentUser.RealName;
            }

            Label lblStatus = new Label();
            lblStatus.Text = "状态：";
            lblStatus.Left = 270;
            lblStatus.Top = 100;
            lblStatus.Width = 60;

            cmbStatus = new ComboBox();
            cmbStatus.Left = 330;
            cmbStatus.Top = 96;
            cmbStatus.Width = 120;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("已发布");
            cmbStatus.Items.Add("草稿");
            cmbStatus.Items.Add("已撤回");
            cmbStatus.SelectedIndex = 0;

            Label lblContent = new Label();
            lblContent.Text = "公告内容：";
            lblContent.Left = 20;
            lblContent.Top = 140;
            lblContent.Width = 80;

            txtContent = new TextBox();
            txtContent.Left = 100;
            txtContent.Top = 136;
            txtContent.Width = 580;
            txtContent.Height = 75;
            txtContent.Multiline = true;
            txtContent.ScrollBars = ScrollBars.Vertical;

            btnAdd = new Button();
            btnAdd.Text = "发布公告";
            btnAdd.Left = 720;
            btnAdd.Top = 115;
            btnAdd.Width = 90;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button();
            btnUpdate.Text = "修改公告";
            btnUpdate.Left = 820;
            btnUpdate.Top = 115;
            btnUpdate.Width = 90;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button();
            btnDelete.Text = "删除公告";
            btnDelete.Left = 720;
            btnDelete.Top = 155;
            btnDelete.Width = 90;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 820;
            btnClear.Top = 155;
            btnClear.Width = 90;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.Add(lblTitleMain);
            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(txtTitle);
            inputPanel.Controls.Add(lblType);
            inputPanel.Controls.Add(cmbNoticeType);
            inputPanel.Controls.Add(lblScope);
            inputPanel.Controls.Add(cmbTargetScope);
            inputPanel.Controls.Add(lblPublisher);
            inputPanel.Controls.Add(txtPublisher);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbStatus);
            inputPanel.Controls.Add(lblContent);
            inputPanel.Controls.Add(txtContent);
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

            Button btnViewDetail = new Button();
            btnViewDetail.Text = "查看详情";
            btnViewDetail.Left = 570;
            btnViewDetail.Top = 10;
            btnViewDetail.Width = 90;
            btnViewDetail.Height = 28;
            btnViewDetail.Click += BtnViewDetail_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);
            searchPanel.Controls.Add(btnViewDetail);

            dgvNotices = new DataGridView();
            dgvNotices.Dock = DockStyle.Fill;
            dgvNotices.AllowUserToAddRows = false;
            dgvNotices.ReadOnly = true;
            dgvNotices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotices.MultiSelect = false;
            dgvNotices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotices.CellClick += DgvNotices_CellClick;
            dgvNotices.CellDoubleClick += DgvNotices_CellDoubleClick;

            Controls.Add(dgvNotices);
            Controls.Add(searchPanel);
            Controls.Add(inputPanel);
        }

        private void SetPermission()
        {
            bool canManage = NoticeService.CanManageNotice();

            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            btnClear.Enabled = true;

            txtTitle.ReadOnly = !canManage;
            txtPublisher.ReadOnly = !canManage;
            txtContent.ReadOnly = !canManage;

            cmbNoticeType.Enabled = canManage;
            cmbTargetScope.Enabled = canManage;
            cmbStatus.Enabled = canManage;
        }

        private void LoadData()
        {
            try
            {
                DataTable table;

                if (txtSearch == null || string.IsNullOrWhiteSpace(txtSearch.Text.Trim()))
                {
                    table = NoticeService.GetNoticesByCurrentRole();
                }
                else
                {
                    table = NoticeService.Search(txtSearch.Text.Trim());
                }

                dgvNotices.DataSource = table;
                SetGridHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载公告数据失败：\n" + ex.Message);
            }
        }

        private void SetGridHeader()
        {
            if (dgvNotices == null)
            {
                return;
            }

            if (dgvNotices.Columns == null || dgvNotices.Columns.Count == 0)
            {
                return;
            }

            SetColumn("id", "编号", false);
            SetColumn("title", "公告标题", true);
            SetColumn("notice_type", "公告类型", true);
            SetColumn("target_scope", "接收范围", true);
            SetColumn("content", "公告内容", true);
            SetColumn("publisher", "发布人", true);
            SetColumn("status", "状态", true);
            SetColumn("created_at", "发布时间", true);
        }

        private void SetColumn(string columnName, string headerText, bool visible)
        {
            if (dgvNotices == null)
            {
                return;
            }

            if (dgvNotices.Columns == null)
            {
                return;
            }

            DataGridViewColumn column = null;

            foreach (DataGridViewColumn item in dgvNotices.Columns)
            {
                if (item.Name == columnName)
                {
                    column = item;
                    break;
                }
            }

            if (column == null)
            {
                return;
            }

            column.HeaderText = headerText;
            column.Visible = visible;
        }

        private Notice GetNoticeFromInput()
        {
            Notice notice = new Notice();

            notice.Id = selectedId;
            notice.Title = txtTitle.Text.Trim();
            notice.NoticeType = cmbNoticeType.Text.Trim();
            notice.TargetScope = cmbTargetScope.Text.Trim();
            notice.Content = txtContent.Text.Trim();
            notice.Publisher = txtPublisher.Text.Trim();
            notice.Status = cmbStatus.Text.Trim();

            return notice;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Notice notice = GetNoticeFromInput();

            bool success = NoticeService.Add(notice, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Notice notice = GetNoticeFromInput();

            bool success = NoticeService.Update(notice, out string message);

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
                MessageBox.Show("请先选择要删除的公告");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该公告吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = NoticeService.Delete(
                selectedId,
                txtTitle.Text.Trim(),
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

        private void BtnViewDetail_Click(object sender, EventArgs e)
        {
            ShowNoticeDetail();
        }

        private void DgvNotices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvNotices.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);

            txtTitle.Text = GetCellValue(row, "title");
            cmbNoticeType.Text = GetCellValue(row, "notice_type");
            cmbTargetScope.Text = GetCellValue(row, "target_scope");
            txtContent.Text = GetCellValue(row, "content");
            txtPublisher.Text = GetCellValue(row, "publisher");
            cmbStatus.Text = GetCellValue(row, "status");
        }

        private void DgvNotices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DgvNotices_CellClick(sender, e);
                ShowNoticeDetail();
            }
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

        private void ShowNoticeDetail()
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("请先选择要查看的公告");
                return;
            }

            string detail =
                "标题：" + txtTitle.Text + "\n\n" +
                "类型：" + cmbNoticeType.Text + "\n\n" +
                "接收范围：" + cmbTargetScope.Text + "\n\n" +
                "发布人：" + txtPublisher.Text + "\n\n" +
                "状态：" + cmbStatus.Text + "\n\n" +
                "内容：\n" + txtContent.Text;

            MessageBox.Show(detail, "公告详情", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtTitle.Text = "";

            if (cmbNoticeType.Items.Count > 0)
            {
                cmbNoticeType.SelectedIndex = 0;
            }

            if (cmbTargetScope.Items.Count > 0)
            {
                cmbTargetScope.SelectedIndex = 0;
            }

            txtContent.Text = "";

            if (UserService.CurrentUser != null)
            {
                txtPublisher.Text = UserService.CurrentUser.RealName;
            }
            else
            {
                txtPublisher.Text = "";
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            if (dgvNotices != null)
            {
                dgvNotices.ClearSelection();
            }
        }
    }
}