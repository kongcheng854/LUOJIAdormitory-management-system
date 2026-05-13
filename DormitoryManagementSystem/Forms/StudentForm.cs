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
    public class StudentForm : Form
    {
        private DataGridView dgvStudents;

        private TextBox txtStudentNo;
        private TextBox txtName;
        private ComboBox cmbGender;
        private TextBox txtClassName;
        private TextBox txtMajor;
        private TextBox txtPhone;
        private TextBox txtEmergencyContact;
        private TextBox txtHomeAddress;
        private TextBox txtSearch;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnRefresh;

        private int selectedId = 0;

        public StudentForm()
        {
            Text = "学生信息管理";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadData();
        }

        private void InitControls()
        {
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 185;
            topPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "学生信息管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 250;
            lblTitle.Height = 30;

            Label lblStudentNo = new Label();
            lblStudentNo.Text = "学号：";
            lblStudentNo.Left = 20;
            lblStudentNo.Top = 60;
            lblStudentNo.Width = 70;

            txtStudentNo = new TextBox();
            txtStudentNo.Left = 90;
            txtStudentNo.Top = 56;
            txtStudentNo.Width = 140;

            Label lblName = new Label();
            lblName.Text = "姓名：";
            lblName.Left = 250;
            lblName.Top = 60;
            lblName.Width = 70;

            txtName = new TextBox();
            txtName.Left = 320;
            txtName.Top = 56;
            txtName.Width = 140;

            Label lblGender = new Label();
            lblGender.Text = "性别：";
            lblGender.Left = 480;
            lblGender.Top = 60;
            lblGender.Width = 70;

            cmbGender = new ComboBox();
            cmbGender.Left = 550;
            cmbGender.Top = 56;
            cmbGender.Width = 120;
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Add("男");
            cmbGender.Items.Add("女");
            cmbGender.SelectedIndex = 0;

            Label lblClassName = new Label();
            lblClassName.Text = "班级：";
            lblClassName.Left = 20;
            lblClassName.Top = 100;
            lblClassName.Width = 70;

            txtClassName = new TextBox();
            txtClassName.Left = 90;
            txtClassName.Top = 96;
            txtClassName.Width = 140;

            Label lblMajor = new Label();
            lblMajor.Text = "专业：";
            lblMajor.Left = 250;
            lblMajor.Top = 100;
            lblMajor.Width = 70;

            txtMajor = new TextBox();
            txtMajor.Left = 320;
            txtMajor.Top = 96;
            txtMajor.Width = 140;

            Label lblPhone = new Label();
            lblPhone.Text = "电话：";
            lblPhone.Left = 480;
            lblPhone.Top = 100;
            lblPhone.Width = 70;

            txtPhone = new TextBox();
            txtPhone.Left = 550;
            txtPhone.Top = 96;
            txtPhone.Width = 140;

            Label lblEmergency = new Label();
            lblEmergency.Text = "紧急联系人：";
            lblEmergency.Left = 20;
            lblEmergency.Top = 140;
            lblEmergency.Width = 90;

            txtEmergencyContact = new TextBox();
            txtEmergencyContact.Left = 110;
            txtEmergencyContact.Top = 136;
            txtEmergencyContact.Width = 120;

            Label lblAddress = new Label();
            lblAddress.Text = "家庭住址：";
            lblAddress.Left = 250;
            lblAddress.Top = 140;
            lblAddress.Width = 70;

            txtHomeAddress = new TextBox();
            txtHomeAddress.Left = 320;
            txtHomeAddress.Top = 136;
            txtHomeAddress.Width = 250;

            btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 710;
            btnAdd.Top = 55;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 795;
            btnUpdate.Top = 55;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 710;
            btnDelete.Top = 95;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 795;
            btnClear.Top = 95;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClear_Click;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblStudentNo);
            topPanel.Controls.Add(txtStudentNo);
            topPanel.Controls.Add(lblName);
            topPanel.Controls.Add(txtName);
            topPanel.Controls.Add(lblGender);
            topPanel.Controls.Add(cmbGender);
            topPanel.Controls.Add(lblClassName);
            topPanel.Controls.Add(txtClassName);
            topPanel.Controls.Add(lblMajor);
            topPanel.Controls.Add(txtMajor);
            topPanel.Controls.Add(lblPhone);
            topPanel.Controls.Add(txtPhone);
            topPanel.Controls.Add(lblEmergency);
            topPanel.Controls.Add(txtEmergencyContact);
            topPanel.Controls.Add(lblAddress);
            topPanel.Controls.Add(txtHomeAddress);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnUpdate);
            topPanel.Controls.Add(btnDelete);
            topPanel.Controls.Add(btnClear);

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
            txtSearch.Width = 220;

            btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 350;
            btnSearch.Top = 10;
            btnSearch.Width = 80;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearch_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 440;
            btnRefresh.Top = 10;
            btnRefresh.Width = 80;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefresh_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvStudents = new DataGridView();
            dgvStudents.Dock = DockStyle.Fill;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.CellClick += DgvStudents_CellClick;

            Controls.Add(dgvStudents);
            Controls.Add(searchPanel);
            Controls.Add(topPanel);
        }

        private void LoadData()
        {
            try
            {
                DataTable table = StudentService.Search(txtSearch == null ? "" : txtSearch.Text.Trim());
                dgvStudents.DataSource = table;
                SetGridHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载学生数据失败：\n" + ex.Message);
            }
        }

        private void SetGridHeader()
        {
            if (dgvStudents.Columns.Count == 0)
            {
                return;
            }

            dgvStudents.Columns["id"].Visible = false;
            dgvStudents.Columns["student_no"].HeaderText = "学号";
            dgvStudents.Columns["name"].HeaderText = "姓名";
            dgvStudents.Columns["gender"].HeaderText = "性别";
            dgvStudents.Columns["class_name"].HeaderText = "班级";
            dgvStudents.Columns["major"].HeaderText = "专业";
            dgvStudents.Columns["phone"].HeaderText = "电话";
            dgvStudents.Columns["emergency_contact"].HeaderText = "紧急联系人";
            dgvStudents.Columns["home_address"].HeaderText = "家庭住址";
            dgvStudents.Columns["created_at"].HeaderText = "创建时间";
        }

        private Student GetStudentFromInput()
        {
            Student student = new Student();

            student.Id = selectedId;
            student.StudentNo = txtStudentNo.Text.Trim();
            student.Name = txtName.Text.Trim();
            student.Gender = cmbGender.Text.Trim();
            student.ClassName = txtClassName.Text.Trim();
            student.Major = txtMajor.Text.Trim();
            student.Phone = txtPhone.Text.Trim();
            student.EmergencyContact = txtEmergencyContact.Text.Trim();
            student.HomeAddress = txtHomeAddress.Text.Trim();

            return student;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Student student = GetStudentFromInput();

            bool success = StudentService.Add(student, out string message);

            MessageBox.Show(message);

            if (success)
            {
                ClearInput();
                LoadData();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Student student = GetStudentFromInput();

            bool success = StudentService.Update(student, out string message);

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
                MessageBox.Show("请先选择要删除的学生");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该学生信息吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = StudentService.Delete(
                selectedId,
                txtStudentNo.Text.Trim(),
                txtName.Text.Trim(),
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

        private void DgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtStudentNo.Text = row.Cells["student_no"].Value.ToString();
            txtName.Text = row.Cells["name"].Value.ToString();
            cmbGender.Text = row.Cells["gender"].Value.ToString();
            txtClassName.Text = row.Cells["class_name"].Value.ToString();
            txtMajor.Text = row.Cells["major"].Value.ToString();
            txtPhone.Text = row.Cells["phone"].Value.ToString();
            txtEmergencyContact.Text = row.Cells["emergency_contact"].Value.ToString();
            txtHomeAddress.Text = row.Cells["home_address"].Value.ToString();
        }

        private void ClearInput()
        {
            selectedId = 0;
            txtStudentNo.Text = "";
            txtName.Text = "";
            cmbGender.SelectedIndex = 0;
            txtClassName.Text = "";
            txtMajor.Text = "";
            txtPhone.Text = "";
            txtEmergencyContact.Text = "";
            txtHomeAddress.Text = "";

            dgvStudents.ClearSelection();
        }
    }
}