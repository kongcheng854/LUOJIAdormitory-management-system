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
    public class StudentAccommodationForm : Form
    {
        private DataGridView dgvAccommodation;

        public StudentAccommodationForm()
        {
            Text = "我的住宿信息";
            Width = 900;
            Height = 500;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadData();
        }

        private void InitControls()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 70;
            topPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "我的住宿信息";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 18;
            lblTitle.Width = 250;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 760;
            btnRefresh.Top = 20;
            btnRefresh.Width = 90;
            btnRefresh.Height = 30;
            btnRefresh.Click += BtnRefresh_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnRefresh);

            dgvAccommodation = new DataGridView();
            dgvAccommodation.Dock = DockStyle.Fill;
            dgvAccommodation.ReadOnly = true;
            dgvAccommodation.AllowUserToAddRows = false;
            dgvAccommodation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccommodation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccommodation.RowHeadersVisible = false;

            Controls.Add(dgvAccommodation);
            Controls.Add(topPanel);
        }

        private void LoadData()
        {
            try
            {
                DataTable table = AccommodationService.GetCurrentStudentAccommodation();
                dgvAccommodation.DataSource = table;

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("没有找到你的住宿信息，请联系宿管或管理员进行床位分配。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载住宿信息失败：\n" + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}