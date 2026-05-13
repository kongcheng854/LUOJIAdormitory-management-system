using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class StatisticsForm : Form
    {
        private TabControl tabControl;

        private DataGridView dgvSummary;
        private DataGridView dgvBuildingBeds;
        private DataGridView dgvRepairStatus;
        private DataGridView dgvRepairType;
        private DataGridView dgvHygiene;
        private DataGridView dgvViolationStudent;
        private DataGridView dgvViolationType;

        private Button btnRefresh;
        private Button btnExport;

        public StatisticsForm()
        {
            Text = "数据统计与报表";
            Width = 1050;
            Height = 680;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadAllData();
        }

        private void InitControls()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 70;
            topPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "数据统计与报表";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 18;
            lblTitle.Width = 260;
            lblTitle.Height = 35;

            btnRefresh = new Button();
            btnRefresh.Text = "刷新统计";
            btnRefresh.Left = 760;
            btnRefresh.Top = 20;
            btnRefresh.Width = 100;
            btnRefresh.Height = 30;
            btnRefresh.Click += BtnRefresh_Click;

            btnExport = new Button();
            btnExport.Text = "导出当前表";
            btnExport.Left = 875;
            btnExport.Top = 20;
            btnExport.Width = 110;
            btnExport.Height = 30;
            btnExport.Click += BtnExport_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnRefresh);
            topPanel.Controls.Add(btnExport);

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            dgvSummary = CreateGrid();
            dgvBuildingBeds = CreateGrid();
            dgvRepairStatus = CreateGrid();
            dgvRepairType = CreateGrid();
            dgvHygiene = CreateGrid();
            dgvViolationStudent = CreateGrid();
            dgvViolationType = CreateGrid();

            AddTab("基础总览", dgvSummary);
            AddTab("楼栋床位统计", dgvBuildingBeds);
            AddTab("报修状态统计", dgvRepairStatus);
            AddTab("报修类型统计", dgvRepairType);
            AddTab("卫生平均分排名", dgvHygiene);
            AddTab("违纪学生统计", dgvViolationStudent);
            AddTab("违纪类型统计", dgvViolationType);

            Controls.Add(tabControl);
            Controls.Add(topPanel);
        }

        private DataGridView CreateGrid()
        {
            DataGridView dgv = new DataGridView();

            dgv.Dock = DockStyle.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;

            return dgv;
        }

        private void AddTab(string title, DataGridView grid)
        {
            TabPage page = new TabPage(title);
            page.Controls.Add(grid);
            tabControl.TabPages.Add(page);
        }

        private void LoadAllData()
        {
            try
            {
                dgvSummary.DataSource = StatisticsService.GetSummary();
                dgvBuildingBeds.DataSource = StatisticsService.GetBuildingBedStatistics();
                dgvRepairStatus.DataSource = StatisticsService.GetRepairStatusStatistics();
                dgvRepairType.DataSource = StatisticsService.GetRepairTypeStatistics();
                dgvHygiene.DataSource = StatisticsService.GetHygieneStatistics();
                dgvViolationStudent.DataSource = StatisticsService.GetViolationStudentStatistics();
                dgvViolationType.DataSource = StatisticsService.GetViolationTypeStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "加载统计数据失败：\n" + ex.Message,
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllData();
            MessageBox.Show("统计数据已刷新");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            DataGridView currentGrid = GetCurrentGrid();

            if (currentGrid == null)
            {
                MessageBox.Show("当前没有可导出的表格");
                return;
            }

            if (currentGrid.Rows.Count == 0)
            {
                MessageBox.Show("当前表格没有数据");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "导出统计表";
            dialog.Filter = "CSV 文件 (*.csv)|*.csv";
            dialog.FileName = tabControl.SelectedTab.Text + ".csv";

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                ExportGridToCsv(currentGrid, dialog.FileName);

                MessageBox.Show(
                    "导出成功：\n" + dialog.FileName,
                    "提示",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "导出失败：\n" + ex.Message,
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private DataGridView GetCurrentGrid()
        {
            if (tabControl.SelectedTab == null)
            {
                return null;
            }

            foreach (Control control in tabControl.SelectedTab.Controls)
            {
                DataGridView grid = control as DataGridView;

                if (grid != null)
                {
                    return grid;
                }
            }

            return null;
        }

        private void ExportGridToCsv(DataGridView grid, string filePath)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < grid.Columns.Count; i++)
            {
                if (!grid.Columns[i].Visible)
                {
                    continue;
                }

                sb.Append(EscapeCsv(grid.Columns[i].HeaderText));

                if (i < grid.Columns.Count - 1)
                {
                    sb.Append(",");
                }
            }

            sb.AppendLine();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    if (!grid.Columns[i].Visible)
                    {
                        continue;
                    }

                    object value = row.Cells[i].Value;
                    string text = value == null ? "" : value.ToString();

                    sb.Append(EscapeCsv(text));

                    if (i < grid.Columns.Count - 1)
                    {
                        sb.Append(",");
                    }
                }

                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private string EscapeCsv(string text)
        {
            if (text == null)
            {
                return "\"\"";
            }

            text = text.Replace("\"", "\"\"");

            return "\"" + text + "\"";
        }
    }
}