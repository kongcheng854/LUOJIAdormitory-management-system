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
	public class CounselorAccommodationQueryForm : Form
	{
		private DataGridView dgvAccommodation;
		private TextBox txtSearch;

		public CounselorAccommodationQueryForm()
		{
			Text = "学生住宿查询";
			Width = 1000;
			Height = 650;
			StartPosition = FormStartPosition.CenterScreen;

			InitControls();
			LoadData();
		}

		private void InitControls()
		{
			Panel topPanel = new Panel();
			topPanel.Dock = DockStyle.Top;
			topPanel.Height = 110;
			topPanel.BackColor = Color.FromArgb(245, 247, 250);

			Label lblTitle = new Label();
			lblTitle.Text = "学生住宿查询";
			lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
			lblTitle.Left = 20;
			lblTitle.Top = 15;
			lblTitle.Width = 250;

			Label lblSearch = new Label();
			lblSearch.Text = "查询关键词：";
			lblSearch.Left = 20;
			lblSearch.Top = 65;
			lblSearch.Width = 90;

			txtSearch = new TextBox();
			txtSearch.Left = 110;
			txtSearch.Top = 61;
			txtSearch.Width = 260;

			Button btnSearch = new Button();
			btnSearch.Text = "查询";
			btnSearch.Left = 390;
			btnSearch.Top = 59;
			btnSearch.Width = 80;
			btnSearch.Height = 28;
			btnSearch.Click += BtnSearch_Click;

			Button btnRefresh = new Button();
			btnRefresh.Text = "刷新";
			btnRefresh.Left = 480;
			btnRefresh.Top = 59;
			btnRefresh.Width = 80;
			btnRefresh.Height = 28;
			btnRefresh.Click += BtnRefresh_Click;

			topPanel.Controls.Add(lblTitle);
			topPanel.Controls.Add(lblSearch);
			topPanel.Controls.Add(txtSearch);
			topPanel.Controls.Add(btnSearch);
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
				DataTable table = AccommodationService.QueryAllAccommodation(txtSearch == null ? "" : txtSearch.Text.Trim());
				dgvAccommodation.DataSource = table;
			}
			catch (Exception ex)
			{
				MessageBox.Show("加载学生住宿数据失败：\n" + ex.Message);
			}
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
	}
}